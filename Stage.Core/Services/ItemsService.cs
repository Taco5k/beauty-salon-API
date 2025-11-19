using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Models.DTOs;
using Stage.Core.Data;
using Stage.Core.Extensions;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services;

public interface IItemsService
{
	#region CRUD
	Task<Response<PagedList<ItemDTO>>> GetAll(ItemFilter filter);
	Task<Response<ItemDTO>> GetById(Guid id);
	Task<Response<ItemDTO>> Create(ItemFormDTO form);
	Task Update(ItemUpdateDTO update);
	Task Delete(Guid id);
	#endregion

	#region Erp
	Task SyncAll();
	#endregion
}

public class ItemsService : BaseService, IItemsService
{
	public ItemsService(MasterDbContext context, IMapper mapper): base(context, mapper)
	{}

	public async Task<Response<PagedList<ItemDTO>>> GetAll(ItemFilter filter)
	{
		var items = await _context.Items
			.Include(e => e.Discount)
			
			.WhereBaseFilter(filter)
			
			.Where(e => filter.CreatorId == null || e.CreatorId == filter.CreatorId)
			
			.Where(e => filter.CreationType == null || e.CreationType == filter.CreationType)
			.Where(e => filter.Type == null || e.Type == filter.Type)
			.Where(e => filter.State == null || e.State == filter.State)
			
			.Where(e => filter.MinPrice == null || e.Price >= filter.MinPrice)
			.Where(e => filter.MaxPrice == null || e.Price <= filter.MaxPrice)
			
			.Where(e => filter.MinDiscountPercentage == null || e.Discount.Percentage >= filter.MinDiscountPercentage)
			.Where(e => filter.MaxDiscountPercentage == null || e.Discount.Percentage <= filter.MaxDiscountPercentage)
			
			.Where(e => filter.MinDiscountAmount == null || e.Discount.Amount >= filter.MinDiscountAmount)
			.Where(e => filter.MaxDiscountAmount == null || e.Discount.Amount <= filter.MaxDiscountAmount)
			
            .Where(e => filter.MinDuration == null || e.Duration >= filter.MinDuration)
			.Where(e => filter.MaxDuration == null || e.Duration <= filter.MaxDuration)
			
			.Where(e => filter.Name == null || e.Name.ToLower().Contains(filter.Name.ToLower()))
				
			.Where(e => filter.CategoriesIds == null || 
			            filter.CategoriesIds.Contains(e.CategoryId) || 
			            e.Category.Parents.Any(p => filter.CategoriesIds.Contains(p.ParentId.Value)))
			.Where(e => filter.barcode == null || e.barcode == filter.barcode)
			
			.OrderByCreationDate()
			.ProjectTo<ItemDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<ItemDTO>>(items, null, 200);
	}

	public async Task<Response<ItemDTO>> GetById(Guid id)
	{
        var dto = await _context.Items.Where(e => e.Id == id)
	        .Include(e => e.Discount)
	        .ProjectTo<ItemDTO>(_mapper.ConfigurationProvider)
	        .FirstOrDefaultAsync();
        if (dto == null)
	        ErrResponseThrower.NotFound("Item not found");
		return new Response<ItemDTO>(dto, null, 200);
	}

	public async Task<Response<ItemDTO>> Create(ItemFormDTO form)
	{
		await _context.EnsureEntityExists<ItemCategory>(form.CategoryId, "Category not found");
		await _context.EnsureEntitiesIdsExists<EmployeesGroup>(form.EmployeesGroupsIds, "Employee groups not found");
		
		form.Serial = await _context.GetNextItemSerial();
		
	    var item = _mapper.Map<Item>(form, opts => opts.Items["DbContext"] = _context);
	    await item.EnsureFinalPriceIsValid();
	    
	    await _context.Items.AddAsync(item);
	    //item.FrappeId = await FrappeClient.Sync(_mapper.Map<ItemDTOFrappe>(item), "Item");
	    //await FrappeClient.Sync(_mapper.Map<ItemPriceDTOFrappe>(item), "Item Price");
	    await _context.SaveChangesAsync();

	    var dto = await _context.GetById<Item, ItemDTO>(item.Id);
		return new Response<ItemDTO>(dto, null, 200);
	}

	public async Task Update(ItemUpdateDTO update)
	{
		await _context.EnsureEntityExists<ItemCategory>(update.CategoryId, "Category not found");
		await _context.EnsureEntitiesIdsExists<EmployeesGroup>(update.EmployeesGroupsIds, "Employee groups not found");
		
		var item = await _context.GetOrException<Item>(e =>
				e.Id == update.Id,
			i => i
				.Include(e => e.Discount)
				.Include(e => e.EmployeesGroups));
		var tmp = item.Price; //TODO-FIX this is a temporary solution

		_mapper.Map(update, item, opts: opts => opts.Items["DbContext"] = _context);
		item.Price = update.Price ?? tmp;
		await item.EnsureFinalPriceIsValid();
	    _context.Update(item);
	    // item.FrappeId = await FrappeClient.Sync(
		   //  _mapper.Map<ItemDTOFrappe>(item),
		   //  "Item",
		   //  item.FrappeId
	    // );
	    await _context.SaveChangesAsync();
	}
	
	public async Task Delete(Guid id)
	{
		var itemIsInProcessingCarts = await _context.CartItems
			.Where(e => e.ItemId == id)
			.Where(e => e.Cart.State == CartState.PROCESSING)
			.AnyAsync();
		if (itemIsInProcessingCarts)
			ErrResponseThrower.BadRequest("Item is used in some carts, delete it from the carts first in order to delete the item");
		
	    await _context.SoftDeleteOrException<Item>(id);
	}

	public async Task SyncAll()
	{
		var itemsToSync = await _context.Items
			.Include(e => e.Discount)
			.Where(e => !e.IsDeleted)
			//.Where(e => String.IsNullOrEmpty(e.FrappeId))
			.ToListAsync();
		foreach (var item in itemsToSync)
		{
			// item.FrappeId = await FrappeClient.Sync(
			// 	_mapper.Map<ItemDTOFrappe>(item),
			// 	"Item",
			// 	item.FrappeId);
			//await FrappeClient.Sync(_mapper.Map<ItemPriceDTOFrappe>(item), "Item Price");
			_context.Update(item);
			await _context.SaveChangesAsync();
		}
	}
}
