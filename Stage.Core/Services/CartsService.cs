using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Models.DTOs;
using Stage.Core.Data;
using Stage.Core.Extensions;
using Stage.Core.Helpers;
using Stage.Core.Models.Entities;
using Stage.Core.Services.Notifications;

namespace Stage.Core.Services;
public interface ICartsService
{
	Task<CartsRespone<PagedList<CartDTO>>> GetAll(CartFilter filter);
	Task<CartItemResponse<PagedList<CartItemDTO>>> GetAllCartItems(CartItemFilter filter);
	
	Task<Response<CartDTO>> GetById(Guid id);
	Task<Response<CartDTO>> GetByCustomerId(Guid customerId);
	Task<Response<CartDTO>> Create(CartFormDTO form);
	Task<Response<CartDTO>> Update(CartUpdateDTO update);

	Task<Response<CartDTO>> Act(CartActionForm actionForm);

	Task SetDiscountToCartItem(CartItemDiscountForm form);
	
	Task<Response<CartDTO>> EmptyAndHideCart(Guid id);
}

public class CartsService : BaseService, ICartsService
{
	private readonly ICustomersService _customersService;
	private readonly IHelperNotifications _helperNotifications;
	private readonly IHttpContextAccessor _httpContextAccessor;
	
	public CartsService(MasterDbContext context, IMapper mapper, ICustomersService customersService, IHelperNotifications helperNotifications, IHttpContextAccessor httpContextAccessor): base(context, mapper)
	{
		_customersService = customersService;
		_helperNotifications = helperNotifications;
		_httpContextAccessor = httpContextAccessor;
	}

	public async Task<CartsRespone<PagedList<CartDTO>>> GetAll(CartFilter filter)
	{
		
		var query =  _context.Carts
			.Include(e=>e.Items)
			.ThenInclude(e=>e.Item)
			.ThenInclude(e=>e.Category)				// todo this probably affects performance
			.Include(e => e.Discount)
			//.Include(e=>e.UsersWhoModifiedItems)
	        .Include(e => e.Items)
	        .ThenInclude(e => e.Item)
	        .ThenInclude(e => e.Discount)
			.Include(e => e.Items)
			.ThenInclude(e => e.Discount)
	        
			.WhereBaseFilter(filter)
			
		//	.Where(e => e.Items.Any())
            
			.Where(e => e.State != CartState.PENDING)
			
			//.Where(e=>e.Items.Any() || e.HideInGetAllIfEmpty!=true)
			.Where(e=> filter.DoctorId==null||e.UsersWhoModifiedItems.Any(e=>e.Id==filter.DoctorId))
			.Where(e => filter.CustomerId == null || e.CustomerId == filter.CustomerId)
			.Where(e => filter.CustomerName == null || e.Customer.Name.ToLower().Contains(filter.CustomerName.ToLower()))
			.Where(e => filter.CustomerPhone == null || e.Customer.Phone.ToLower().Contains(filter.CustomerPhone.ToLower()))
			.Where(e=>filter.CustomerTypes==null || filter.CustomerTypes.Contains(e.Customer.Type))
			
			.Where(e => filter.ItemId == null || e.Items.Any(e => e.Id == filter.ItemId))
			
			.Where(e => filter.ItemId == null || e.Items.Any(e => e.Id == filter.ItemId))
			
			.Where(e => filter.Serial == null || e.Serial == filter.Serial)
			
			.Where(e => filter.States == null || filter.States.Contains(e.State))
			.Where(e=>filter.BelongsTo==null || (  e.Items.Any(ci => ci.Item.Category != null && 
			                                                            filter.BelongsTo.Contains(ci.Item.Category.BelongsTo.Value))))
			.Where(e => filter.MaxPricePaid == null || e.PricePaid <= filter.MaxPricePaid)
	        
			.Where(e => filter.MinPriceTotal == null || e.PriceTotal >= filter.MinPriceTotal)
			.Where(e => filter.MaxPriceTotal == null || e.PriceTotal <= filter.MaxPriceTotal)
	        
			.Where(e => filter.MinDiscountPercentage == null || e.Discount.Percentage >= filter.MinDiscountPercentage)
			.Where(e => filter.MaxDiscountPercentage == null || e.Discount.Percentage <= filter.MaxDiscountPercentage)
			
			.Where(e => filter.MinDiscountAmount == null || e.Discount.Amount >= filter.MinDiscountAmount)
			.Where(e => filter.MaxDiscountAmount == null || e.Discount.Amount <= filter.MaxDiscountAmount)
			
			.Where(e => filter.MinDateOfInvoice == null || e.DateOfInvoice >= filter.MinDateOfInvoice)
			.Where(e => filter.MaxDateOfInvoice == null || e.DateOfInvoice <= filter.MaxDateOfInvoice)
			
			.Where(e => 
					(filter.IsEmpty == null) || 
					(filter.IsEmpty == true && !e.Items.Any()) ||
					(filter.IsEmpty == false && e.Items.Any())
						);
		decimal? totalPrice =(decimal?) await query.SumAsync(e =>(double?) e.PriceTotal);
		decimal? totalPaid = (decimal?)await query.SumAsync(e => (double?)e.PricePaid);

		decimal? totalRemaining = totalPrice - totalPaid;
		
		
			
		var carts = filter.SortByDateOfInvoice
			? await query.OrderByDescending(cart => cart.DateOfInvoice ?? DateTime.MinValue) // Nulls go last
				.ProjectTo<CartDTO>(_mapper.ConfigurationProvider)
				.Paginate(filter)
			: await query.OrderByDescending(cart => cart.CreatedAt) 
				.ProjectTo<CartDTO>(_mapper.ConfigurationProvider)
				.Paginate(filter);

		return new CartsRespone<PagedList<CartDTO>>(carts, null, 200,totalPrice,totalPaid,totalRemaining);
	}

	public async Task<Response<CartDTO>> GetById(Guid id)
	{
        var dto = await _context.Carts.Where(e => e.Id == id)
	        .Include(e => e.Discount)
	        .Include(e => e.Items)
	        .ThenInclude(e => e.Item)
	        .ThenInclude(e => e.Discount)
	        .Include(e => e.Items)
	        .ThenInclude(e => e.Discount)
	        
	        .ProjectTo<CartDTO>(_mapper.ConfigurationProvider)
	        .FirstOrDefaultAsync();
        if (dto == null)
	        ErrResponseThrower.NotFound("Cart not found");
        
		return new Response<CartDTO>(dto, null, 200);
	}

	public async Task<Response<CartDTO>> GetByCustomerId(Guid customerId)
	{
		await _context.EnsureEntityExists<Customer>(customerId);
		return new Response<CartDTO>(
			await Cart.GetCustomerCartDTO(_context, _mapper, customerId),
			null,
			200);
	}

	public async Task<Response<CartDTO>> Create(CartFormDTO form)
	{
		await _context.EnsureEntityExists<Customer>(form.CustomerId, "Customer not found");
		if (form.NewCustomer != null)
		{
			var newCustomer = await _customersService.Create(form.NewCustomer);
			form.CustomerId = newCustomer.Data.Id;
		}
		form.Serial = await _context.GetNextCartSerial();
		var dto = await _context.CreateWithMapper<Cart, CartDTO>(form, _mapper);
		return new Response<CartDTO>(dto, null, 200);
	}

	public async Task<Response<CartDTO>> Update(CartUpdateDTO update)
	{
		var actor= await _context.GetByIdOrException<User>(update.ActorId.GetValueOrDefault(),
			"Actor user not found");
		await _context.EnsureEntityExists<Customer>(update.CustomerId, "Customer not found");
		
		var oldItemsIds = update.Items
			.Where(e => e.Id != null)
			.Select(e => e.Id).ToList();

		if (update.CustomerId != null)
		{
			var tmp = await Cart.GetCustomerCart(_context, update.CustomerId.GetValueOrDefault());
			update.Id = tmp.Id;
		}
		
		var cart = await _context.GetByIdOrException<Cart>(update.Id,
			includes: e => e
				.Include(e => e.Discount)
				.Include(e=>e.UsersWhoModifiedItems)
				.Include(e => e.Items)
				.ThenInclude(e => e.Discount),
			"Cart not found");
		
		#region Validations
		if (cart.State != CartState.PROCESSING)
			ErrResponseThrower.BadRequest("You can only modify the items of a cart of state Processing");

		foreach (var cartItemForm in update.Items.ToList())
		{
			await _context.EnsureEntityExists<Item>(cartItemForm.ItemId, "Item not found");
			await _context.EnsureEntityExists<Employee>(cartItemForm.EmployeeId, "Employee not found");
			if (cartItemForm.Id != null)
				await _context.EnsureCartItemBelongsToThisCart(cartItemForm.Id, update.Id);

			if (cartItemForm.Id != null)
			{
				var cartItem = await _context.CartItems
					.Where(e => e.Id == cartItemForm.Id)
					.FirstOrDefaultAsync();
				if (cartItem.ItemId != cartItemForm.ItemId)
					ErrResponseThrower.BadRequest("This cart is invalid for modification of their items ids");
				
				_mapper.Map(cartItemForm, cartItem);
				update.Items.Remove(cartItemForm);
			}
		}
		#endregion

		var oldItems = cart.Items.Where(e => oldItemsIds.Contains(e.Id)).ToList();
		foreach (var oldItem in oldItems)
		{
			var discountForm = update.Items
				.FirstOrDefault(item => item.Id == oldItem.Id)?.Discount;

			if (discountForm != null)
			{
				_mapper.Map(discountForm, oldItem.Discount);
			}
		}
		var newItems = _mapper.Map<List<CartItem>>(update.Items).ToList();
		var items = oldItems.Concat(newItems).ToList();
		cart.Items = items;
		if(cart.Items.Any()) cart.HideInGetAllIfEmpty = false;
		// check if users who modified the cart are null then create a list if not just add
		cart.UsersWhoModifiedItems ??= new List<User>();
		cart.UsersWhoModifiedItems.Add(actor);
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
				.Include(e=>e.PaymentLogs)
				.Include(e => e.Customer)
				.Include(e => e.Discount)
				.Include(e => e.Items)
				.ThenInclude(e => e.Item)
				.ThenInclude(e => e.Discount)
				.Include(e => e.Items)
				.ThenInclude(e => e.Discount)
				.Include(e => e.Customer)
			);

		if (actionForm.Action == CartAction.SET_TO_INVOICE)
		{
			if (cart.State != CartState.PROCESSING)
				ErrResponseThrower.BadRequest("This cart is not of state processing");
			
			cart.State = CartState.INVOICE;
			if (actionForm.ActorId != null)
			{
				var user = await _context.GetByIdOrException<User>(actionForm.ActorId.Value);
				cart.UserWhoSetInovoicedId = user.Id;
				cart.UserWhoSetInovoiced = user;
			}
			await _context.EnsureAmountToPayByWalletIsValid(cart.CustomerId, actionForm.AmountToPayByWallet);
			cart.PricePaid = actionForm.AmountToPay.GetValueOrDefault() + actionForm.AmountToPayByWallet.GetValueOrDefault();
			
			cart.PriceTotal = cart.GetFinalPrice();
			cart.EnsurePaidPriceIsValid();
			if (cart.PricePaid == 0)
				cart.State = CartState.UNPAID;
			cart.DateOfInvoice = actionForm.DateOfInvoice ?? DateTime.UtcNow;
			_context.Update(cart);
			await _context.SaveChangesAsync();
			//TODO cart payment log
			await CartPaymentLog.Capture(_context, cart.Id);
			await CustomerWallet.CutPrice(_context, cart.CustomerId, actionForm.AmountToPayByWallet, _httpContextAccessor.HttpContext.GetCurUserId().GetValueOrDefault(), cart.Id);
			if (actionForm.AmountToPayByWallet != 0 && actionForm.AmountToPayByWallet != null)
			{
				var transactionLog = new AllTransactionsLogs()
				{
					CreatedAt =actionForm.DateOfInvoice ?? DateTime.UtcNow,
					CartId = cart.Id,
					CustomerId = cart.CustomerId,
					Amount = actionForm.AmountToPayByWallet.Value,
					Type = AllTransactionsLogType.PayWithWallet
				};
				_context.Add(transactionLog);
				await _context.SaveChangesAsync();
			}
			if(actionForm.AmountToPay != 0 && actionForm.AmountToPay != null)
			{
				var transactionLog = new AllTransactionsLogs()
				{
					CreatedAt =actionForm.DateOfInvoice ?? DateTime.UtcNow,
					CartId = cart.Id,
					CustomerId = cart.CustomerId,
					Amount = actionForm.AmountToPay.Value,
					Type = AllTransactionsLogType.PayWithCash
				};
				_context.Add(transactionLog);
				await _context.SaveChangesAsync();
			}

			//await FrappeClient.PostInvoice(_mapper.Map<CartDTOFrappeInvoice>(cart));
			// if (cart.PricePaid != 0)
			// {
			// 	var paymentName = await FrappeClient.Sync(new PaymentEntryFrappeDTO(cart.Customer.FrappeId, cart.PricePaid.GetValueOrDefault()),
			// 		"Payment Entry");
			// }
			await _helperNotifications.Send_NewInvoice(actionForm.Id);
			await _helperNotifications.Send_NewSuspiciousInvoice(actionForm.Id);
			var roundedPrice = Math.Round(cart.PriceTotal ?? 0m, MidpointRounding.AwayFromZero);
			if(cart.Customer.PhoneCountryCode==null) cart.Customer.PhoneCountryCode = "+964";
			if (actionForm.SendWhatsAppNotificationForSetInvoice.GetValueOrDefault())
				_ = Task.Run(() => TexaClient.Send(
					cart.Customer.PhoneCountryCode + cart.Customer.Phone,
					$"📢 *تم إنشاء الفاتورة بنجاح!* 🧾\n\n" +
					$"👤 *العميل:* {cart.Customer.Name}\n" +
					$"📅 *التاريخ:* {cart.CreatedAt:yyyy-MM-dd HH:mm}\n" +
					$"🛒 *العناصر المشتراة:* {string.Join(", ", cart.Items.Select(e => e.Item.Name))}\n\n" +
					$"💰 *المبلغ الإجمالي:* {roundedPrice}\n\n" +
					$"✅ شكرًا لك على شرائك! إذا كان لديك أي استفسارات، لا تتردد في التواصل معنا."
				)); 


			
		}
		else if (actionForm.Action == CartAction.PAY)
		{
			#region Pre-Pay
			if (cart.State != CartState.INVOICE &&cart.State != CartState.UNPAID)
				ErrResponseThrower.BadRequest("This cart is not an invoice yet");

			await _context.EnsureAmountToPayByWalletIsValid(cart.CustomerId, actionForm.AmountToPayByWallet);
			#endregion

			#region Pay
            var amountToPay = 
				actionForm.AmountToPay.GetValueOrDefault() + 
				actionForm.AmountToPayByWallet.GetValueOrDefault();
            cart.PricePaid = cart.PricePaid.GetValueOrDefault() + amountToPay;
			cart.EnsurePaidPriceIsValid();
			
			// if (cart.PricePaid != 0)
			// {
			// 	var paymentName = await FrappeClient.Sync(new PaymentEntryFrappeDTO(cart.Customer.FrappeId, amountToPay),
			// 		"Payment Entry");
			// 	
			// }
			_context.Update(cart);
			await _context.SaveChangesAsync();
			
			#endregion
			
			#region Post-Pay
			await CartPaymentLog.Capture(_context, cart.Id);
			await CustomerWallet.CutPrice(_context, cart.CustomerId, actionForm.AmountToPayByWallet, _httpContextAccessor.HttpContext.GetCurUserId().GetValueOrDefault(), cart.Id);
			
			if (actionForm.AmountToPayByWallet != 0 && actionForm.AmountToPayByWallet != null)
			{
				var transactionLog = new AllTransactionsLogs()
				{
					CreatedAt =actionForm.DateOfInvoice ?? DateTime.UtcNow,
					CartId = cart.Id,
					CustomerId = cart.CustomerId,
					Amount = actionForm.AmountToPayByWallet.Value,
					Type = AllTransactionsLogType.PayWithWallet,
					IsDelayedPayment = cart.DateOfInvoice.HasValue &&
                                       DateTime.UtcNow.Date > cart.DateOfInvoice.Value.Date

				};
				_context.Add(transactionLog);
				await _context.SaveChangesAsync();
			}
			if(actionForm.AmountToPay != 0 && actionForm.AmountToPay != null)
			{
				var transactionLog = new AllTransactionsLogs()
				{
					CreatedAt =actionForm.DateOfInvoice ?? DateTime.UtcNow,
					CartId = cart.Id,
					CustomerId = cart.CustomerId,
					Amount = actionForm.AmountToPay.Value,
					Type = AllTransactionsLogType.PayWithCash,
					IsDelayedPayment = cart.DateOfInvoice.HasValue &&
					                   DateTime.UtcNow.Date > cart.DateOfInvoice.Value.Date


				};
				_context.Add(transactionLog);
				await _context.SaveChangesAsync();
			}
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

	public async Task SetDiscountToCartItem(CartItemDiscountForm form)
	{
		var cartItem = await _context.GetByIdOrException<CartItem>(
			form.Id, 
			includes: e => e.Include(e => e.Discount));

		_mapper.Map(form.Discount, cartItem.Discount);
		_context.Update(cartItem);
		await _context.SaveChangesAsync();
	}
	public async Task<Response<CartDTO>> EmptyAndHideCart(Guid id)
	{
		var cart=await _context.Carts
			.Where(e => e.Id == id)
			.Include(e=>e.Items)
			.FirstOrDefaultAsync();
		if(cart.State!=CartState.PROCESSING)
			ErrResponseThrower.BadRequest("You can only delete a cart of state Processing");
		cart.Items.Clear();
		cart.HideInGetAllIfEmpty = true;
		_context.Update(cart);
		await _context.SaveChangesAsync();
		
		return new Response<CartDTO>(null, null, 200);
	}
			public async Task<CartItemResponse<PagedList<CartItemDTO>>> GetAllCartItems(CartItemFilter filter)
			{
				var query = _context.CartItems
					.Where(e =>
						(e.Cart.State == CartState.UNPAID ||
						 e.Cart.State == CartState.INVOICE ||
						 e.Cart.State == CartState.COMPLETED ||
						 e.Cart.State == CartState.COMPLETED_BY_PARTIAL_PAYMENTS)
						&& !e.Cart.IsDeleted)

					.Include(e => e.Item)
					.ThenInclude(e => e.Category)
					.ThenInclude(e => e.Parents)
					.ThenInclude(e => e.Parent)
					.Include(e => e.Employee)
					.ThenInclude(e => e.ItemCategory)
					.Include(e => e.Discount)
					.Include(e => e.Cart)

					.WhereBaseFilter(filter)
					.Where(e => filter.CustomerId == null || e.Cart.CustomerId == filter.CustomerId)
					.Where(e => filter.CustomerName == null ||
					            e.Cart.Customer.Name.ToLower().Contains(filter.CustomerName.ToLower()))
					.Where(e => filter.EmployeeName == null ||
					            e.Employee.Name.ToLower().Contains(filter.EmployeeName.ToLower()))
					.Where(e => filter.ItemName == null || e.Item.Name.ToLower().Contains(filter.ItemName.ToLower()))
					.Where(e => filter.CategoryName == null ||
					            e.Item.Category.Name.ToLower().Contains(filter.CategoryName.ToLower()))
					.Where(e => filter.ParentCategoryName == null ||
					            ((e.Item.Category.Parents != null && e.Item.Category.Parents.Any(p =>
						             p.Parent.Name.ToLower().Contains(filter.ParentCategoryName.ToLower())))
					             && (e.Item.Category.Parents.Any(p => p.ParentId == e.Employee.ItemCategoryId)
					                 && (e.Employee.ItemCategory.Name.ToLower()
						                 .Contains(filter.ParentCategoryName.ToLower()))
					             )))
					.Where(e => filter.MinPrice == null || e.GetFinalPrice() >= filter.MinPrice)
					.Where(e => filter.MaxPrice == null || e.GetFinalPrice() <= filter.MaxPrice)
					.Where(e => filter.MinQuantity == null || e.Quantity >= filter.MinQuantity)
					.Where(e => filter.MaxQuantity == null || e.Quantity <= filter.MaxQuantity)
					.Where(e => filter.FromDate == null || e.Cart.DateOfInvoice >= filter.FromDate)
					.Where(e => filter.ToDate == null || e.Cart.DateOfInvoice <= filter.ToDate)
					.Where(e => filter.BelongsTo == null || e.Item.Category != null &&
						filter.BelongsTo == e.Item.Category.BelongsTo);
				

			// Perform totals before pagination
			var totals = await query
				.Select(e => new 
				{
					FinalPrice = e.GetFinalPrice(),
					OriginalPrice = e.GetOriginalPrice(), 
					Quantity = e.Quantity
				})
				.ToListAsync();			// if this effects performance, consider using a more efficient way to calculate totals

			var totalFinalPrice = totals.Sum(x => x.FinalPrice);
			var totalOriginalPrice = totals.Sum(x => x.OriginalPrice );
			var totalQuantity = totals.Sum(x => x.Quantity);

			// Apply projection and pagination
			var items = await query
				.OrderByDescending(cartItem => cartItem.CreatedAt)
				.ProjectTo<CartItemDTO>(_mapper.ConfigurationProvider)
				.Paginate(filter);

			foreach (var CartItem in items.Items)
			{
				if (CartItem.Item.ParentCategoryNames.Count > 1 && CartItem.Employee.ItemCategoryName != null)
				{
					CartItem.Item.ParentCategoryNames = new List<string>{CartItem.Employee.ItemCategoryName};
					CartItem.ColorHexParentCategorys = new List<string>{CartItem.Employee.ItemCategoryColorHex};
				}
				
			}

			return new CartItemResponse<PagedList<CartItemDTO>>(items, null, 200,
				totalQuantity,
				totalFinalPrice,
				totalOriginalPrice);
		}

}
