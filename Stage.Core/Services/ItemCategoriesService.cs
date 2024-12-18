using AutoMapper;
using AutoMapper.QueryableExtensions;
using Stage.Core.Models.DTOs;
using Stage.Core.Data;
using Stage.Core.Extensions;
using Stage.Core.Helpers;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services;

public interface IItemCategoriesService
{
	Task<Response<PagedList<ItemCategoryDTO>>> GetAll(ItemCategoryFilter filter);
	Task<Response<ItemCategoryDTO>> GetById(Guid id);
	Task<Response<ItemCategoryDTO>> Create(ItemCategoryFormDTO form);
	Task Update(ItemCategoryUpdateDTO update);
	Task Delete(Guid id);
}

public class ItemCategoriesService : BaseService, IItemCategoriesService
{
	public ItemCategoriesService(MasterDbContext context, IMapper mapper): base(context, mapper)
	{}

	public async Task<Response<PagedList<ItemCategoryDTO>>> GetAll(ItemCategoryFilter filter)
	{
		var itemCategories = await _context.ItemCategories
			.WhereBaseFilter(filter)
			
			.Where(e => filter.ParentId == null || e.ParentId == filter.ParentId)
			.Where(e => filter.Depth == null || e.Depth == filter.Depth)
			
			.Where(e => filter.Name == null || e.Name.ToLower().Contains(filter.Name.ToLower()))
			
			.Where(e => filter.BelongsTo == null || e.BelongsTo == filter.BelongsTo)
			
			.OrderByCreationDate()
			.ProjectTo<ItemCategoryDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<ItemCategoryDTO>>(itemCategories, null, 200);
	}

	public async Task<Response<ItemCategoryDTO>> GetById(Guid id)
	{
        var dto = await _context.GetByIdOrException<ItemCategory, ItemCategoryDTO>(id);
		return new Response<ItemCategoryDTO>(dto, null, 200);
	}

	public async Task<Response<ItemCategoryDTO>> Create(ItemCategoryFormDTO form)
	{
		if (form.ParentId != null)
		{
			var parent = await _context.GetByIdOrException<ItemCategory>(form.ParentId.Value, "Parent category not found");
			form.Depth = parent.Depth + 1;
		}
		
	    var dto = await _context.CreateWithMapper<ItemCategory,ItemCategoryDTO>(form, _mapper);

		return new Response<ItemCategoryDTO>(dto, null, 200);
	}

	public async Task Update(ItemCategoryUpdateDTO update)
	{
	    await _context.UpdateWithMapperOrException<ItemCategory,ItemCategoryUpdateDTO>(update, _mapper);
	}

	public async Task Delete(Guid id) =>
	    await _context.SoftDeleteOrException<ItemCategory>(id);
}
