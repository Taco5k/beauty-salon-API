using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation.Validators;
using Microsoft.EntityFrameworkCore;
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
			
			.Where(e => filter.ParentId == null || (e.Parents.Any(e => e.ParentId == filter.ParentId || e.ParentId == filter.ParentId)))
			//.Where(e => filter.Depth == null || e.Depth == filter.Depth)
			.Where(e => filter.Depth == null || 
			            (filter.Depth == 0 && !e.Parents.Any(p => !p.IsDeleted)) || 
			            (filter.Depth == 1 && e.Parents.Any(p => !p.IsDeleted)))
			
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

		await _context.EnsureEntitiesIdsExists<ItemCategory>(form.ParentsIds);
		await _context.EnsureEntitiesIdsExists<ItemCategory>(form.ChildrenIds);

		var itemCategory = _mapper.Map<ItemCategory>(form);
		await _context.AddAsync(itemCategory);
		

		if (form.ParentsIds != null && form.ParentsIds.Any())
		{
			var parents = form.ParentsIds
				.Select(e => new ItemCategoryRelation
				{
					ParentId = e,
					ChildId = itemCategory.Id
				}).ToList();

			await _context.ItemCategoryRelations.AddRangeAsync(parents);
		}

		if (form.ChildrenIds != null && form.ChildrenIds.Any())
		{
			var children = form.ChildrenIds
				.Select(e => new ItemCategoryRelation
				{
					ParentId = itemCategory.Id,
					ChildId = e
				}).ToList();

			await _context.ItemCategoryRelations.AddRangeAsync(children);
		}

		await _context.SaveChangesAsync();

		var dto = await _context.GetById<ItemCategory, ItemCategoryDTO>(itemCategory.Id);
		return new Response<ItemCategoryDTO>(dto, null, 200);
	}


	public async Task Update(ItemCategoryUpdateDTO update)
	{
		var itemCategory = await _context.GetOrException<ItemCategory>(
			e => e.Id == update.Id,
			i => i
				.Include(i => i.Parents)
				.Include(i => i.Children)
				.Include(i => i.Parent)
				);
		await _context.EnsureEntitiesIdsExists<ItemCategory>(update.ParentsIds);
		await _context.EnsureEntitiesIdsExists<ItemCategory>(update.ChildrenIds);

		if (update.ParentsIds != null)
		{
			update.Parents = update.ParentsIds
				.Select(e => new ItemCategoryRelationFormDTO()
				{
					ParentId = e,
					ChildId = update.Id
				}).ToList();
		}
		if (update.ChildrenIds != null)
		{
			update.Children = update.ChildrenIds
				.Select(e => new ItemCategoryRelationFormDTO()
				{
					ParentId = update.Id,
					ChildId = e
				}).ToList();
		}

		_mapper.Map(update, itemCategory);
		_context.Update(itemCategory);
		await _context.SaveChangesAsync();
	}

	public async Task Delete(Guid id) =>
	    await _context.SoftDeleteOrException<ItemCategory>(id);
}
