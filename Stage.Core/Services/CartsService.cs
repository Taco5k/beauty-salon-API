using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Models.DTOs;
using Stage.Core.Data;
using Stage.Core.Extensions;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;
using Stage.Core.Services.Notifications;

namespace Stage.Core.Services;

public interface ICartsService
{
	Task<Response<PagedList<CartDTO>>> GetAll(CartFilter filter);
	Task<Response<CartDTO>> GetById(Guid id);
	Task<Response<CartDTO>> Create(CartFormDTO form);
	Task<Response<CartDTO>> Update(CartUpdateDTO update);

	Task<Response<CartDTO>> Act(CartActionForm actionForm);
}

public class CartsService : BaseService, ICartsService
{
	private readonly ICustomersService _customersService;
	private readonly IHelperNotifications _helperNotifications;
	public CartsService(MasterDbContext context, IMapper mapper, ICustomersService customersService, IHelperNotifications helperNotifications): base(context, mapper)
	{
		_customersService = customersService;
		_helperNotifications = helperNotifications;
	}

	public async Task<Response<PagedList<CartDTO>>> GetAll(CartFilter filter)
	{
		var carts = await _context.Carts
			.Include(e => e.Discount)
	        .Include(e => e.Items)
	        .ThenInclude(e => e.Item)
	        .ThenInclude(e => e.Discount)
	        
			.WhereBaseFilter(filter)
			.Where(e => e.State != CartState.PENDING)
			
			.Where(e => filter.ItemId == null || e.Items.Any(e => e.Id == filter.ItemId))
			
			.Where(e => filter.Serial == null || e.Serial == filter.Serial)
			
			.Where(e => filter.States == null || filter.States.Contains(e.State))
	        
			.Where(e => filter.MinPricePaid == null || e.PricePaid >= filter.MinPricePaid)
			.Where(e => filter.MaxPricePaid == null || e.PricePaid <= filter.MaxPricePaid)
	        
			.Where(e => filter.MinPriceTotal == null || e.PriceTotal >= filter.MinPriceTotal)
			.Where(e => filter.MaxPriceTotal == null || e.PriceTotal <= filter.MaxPriceTotal)
	        
			.Where(e => filter.MinDiscountPercentage == null || e.Discount.Percentage >= filter.MinDiscountPercentage)
			.Where(e => filter.MaxDiscountPercentage == null || e.Discount.Percentage <= filter.MaxDiscountPercentage)
			
			.Where(e => filter.MinDiscountAmount == null || e.Discount.Amount >= filter.MinDiscountAmount)
			.Where(e => filter.MaxDiscountAmount == null || e.Discount.Amount <= filter.MaxDiscountAmount)
			
			.OrderByCreationDate()
			.ProjectTo<CartDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<CartDTO>>(carts, null, 200);
	}

	public async Task<Response<CartDTO>> GetById(Guid id)
	{
        var dto = await _context.Carts.Where(e => e.Id == id)
	        .Include(e => e.Discount)
	        .Include(e => e.Items)
	        .ThenInclude(e => e.Item)
	        .ThenInclude(e => e.Discount)
	        
	        .ProjectTo<CartDTO>(_mapper.ConfigurationProvider)
	        .FirstOrDefaultAsync();
        if (dto == null)
	        ErrResponseThrower.NotFound("Cart not found");
        
		return new Response<CartDTO>(dto, null, 200);
	}

	public async Task<Response<CartDTO>> Create(CartFormDTO form)
	{
		await _context.EnsureEntityExists<Customer>(form.CustomerId, "Customer not found");
		if (form.NewCustomer != null)
		{
			var newCustomer = await _customersService.Create(form.NewCustomer);
			form.CustomerId = newCustomer.Data.Id;
		}

		form.Serial = await _context.GetNextItemSerial();

		var dto = await _context.CreateWithMapper<Cart, CartDTO>(form, _mapper);
		return new Response<CartDTO>(dto, null, 200);
	}

	public async Task<Response<CartDTO>> Update(CartUpdateDTO update)
	{
		var cart = await _context.GetByIdOrException<Cart>(update.Id,
			includes: e => e
				.Include(e => e.Discount)
				.Include(e => e.Items),
			"Cart not found");
		
		if (cart.State != CartState.PROCESSING)
			ErrResponseThrower.BadRequest("You can only modify the items of a cart of state Processing");

		foreach (var cartItemForm in update.Items)
		{
			var item = await _context.Items
				.Where(e => e.Id == cartItemForm.ItemId && !e.IsDeleted)
				.FirstOrDefaultAsync();
			if (item == null)
				ErrResponseThrower.BadRequest("Item with Id {0} not found", cartItemForm.ItemId);
			
			var employee = await _context.Employees
				.Where(e => e.Id == cartItemForm.EmployeeId && !e.IsDeleted)
				.FirstOrDefaultAsync();
			if (employee == null)
				ErrResponseThrower.BadRequest("Employee with Id {0} not found", cartItemForm.EmployeeId);
		}

		_mapper.Map(update, cart);
		_context.Update(cart);
		await _context.SaveChangesAsync();

		return await GetById(update.Id);
	}

	public async Task<Response<CartDTO>> Act(CartActionForm actionForm)
	{
		await _context.EnsureEntityExists<Cart>(actionForm.Id, "Cart not found");

		//TODO-CONSIDER connecting the pay with wallet with the reservation includable is a bad idea in the long-term
		var cart = await _context.GetById<Cart>(
			actionForm.Id,
			e => e
				.Include(e => e.Discount)
				.Include(e => e.Items)
				.ThenInclude(e => e.Item)
				.ThenInclude(e => e.Discount)
			);

		if (actionForm.Action == CartAction.CLOSE)
		{
			if (cart.State != CartState.PROCESSING)
				ErrResponseThrower.BadRequest("This cart is not of state processing");
			
			if (!cart.Items.Any())
				ErrResponseThrower.BadRequest("Cart is empty, please add at least one item");

			cart.State = CartState.CLOSED;
		}
		else if (actionForm.Action == CartAction.SET_TO_INVOICE)
		{
			if (cart.State != CartState.CLOSED)
				ErrResponseThrower.BadRequest("This cart is not of state closed");
			
			cart.State = CartState.INVOICE;
			if (actionForm.Discount != null)
				_mapper.Map(actionForm.Discount, cart.Discount);
			cart.PricePaid = 0;
			cart.PriceTotal = cart.GetFinalPrice();
			cart.EnsurePaidPriceIsValid();

			await _helperNotifications.Send_NewInvoice(actionForm.Id);
			await _helperNotifications.Send_NewSuspiciousInvoice(actionForm.Id);
		}
		else if (actionForm.Action == CartAction.PAY)
		{
			#region Pre-Pay
			if (cart.State != CartState.INVOICE)
				ErrResponseThrower.BadRequest("This cart is not an invoice yet");

			await _context.EnsureAmountToPayByWalletIsValid(cart.CustomerId, actionForm.AmountToPayByWallet);
			#endregion

			#region Pay
			cart.PricePaid += actionForm.AmountToPay + actionForm.AmountToPayByWallet;
			cart.EnsurePaidPriceIsValid();
			
			_context.Update(cart);
			await _context.SaveChangesAsync();
			#endregion

			#region Post-Pay
			await CartPaymentLog.Capture(_context, cart.Id);
			await CustomerWallet.CutPrice(_context, cart.CustomerId, actionForm.AmountToPayByWallet);
			#endregion
			
			return await GetById(actionForm.Id);
		}
		else
		{
			ErrResponseThrower.InternalServerErr("Not implemented yet");
		}

		_context.Update(cart);
		await _context.SaveChangesAsync();

		return await GetById(actionForm.Id);
	}
}
