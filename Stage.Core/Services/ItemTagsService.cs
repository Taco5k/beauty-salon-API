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

public interface IItemTagsService
{
	Task<Response<PagedList<ItemTagDTO>>> GetAll(ItemTagFilter filter);
	Task<Response<ItemTagDTO>> GetById(Guid id);
	Task<Response<ItemTagDTO>> Create(ItemTagFormDTO form);
	Task Update(ItemTagUpdateDTO update);
	Task Delete(Guid id);
}

public class ItemTagsService : BaseService, IItemTagsService
{
	public ItemTagsService(MasterDbContext context, IMapper mapper): base(context, mapper)
	{}

	public async Task<Response<PagedList<ItemTagDTO>>> GetAll(ItemTagFilter filter)
	{
		var itemTags = await _context.ItemTags
			.WhereBaseFilter(filter)
			
			.Where(e => filter.Name == null || e.Name.ToLower().Contains(filter.Name.ToLower()))
			
			.OrderByCreationDate()
			.ProjectTo<ItemTagDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<ItemTagDTO>>(itemTags, null, 200);
	}

	public async Task<Response<ItemTagDTO>> GetById(Guid id)
	{
        var dto = await _context.GetByIdOrException<ItemTag, ItemTagDTO>(id);
		return new Response<ItemTagDTO>(dto, null, 200);
	}

	public async Task<Response<ItemTagDTO>> Create(ItemTagFormDTO form)
	{
	    var dto = await _context.CreateWithMapper<ItemTag,ItemTagDTO>(form, _mapper);

		return new Response<ItemTagDTO>(dto, null, 200);
	}

	public async Task Update(ItemTagUpdateDTO update)
	{
	    await _context.UpdateWithMapperOrException<ItemTag,ItemTagUpdateDTO>(update, _mapper);
	}

	public async Task Delete(Guid id) =>
	    await _context.SoftDeleteOrException<ItemTag>(id);
}
