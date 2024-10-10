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

public interface ICustomerTagsService
{
	Task<Response<PagedList<CustomerTagDTO>>> GetAll(CustomerTagFilter filter);
	Task<Response<CustomerTagDTO>> GetById(Guid id);
	Task<Response<CustomerTagDTO>> Create(CustomerTagFormDTO form);
	Task Update(CustomerTagUpdateDTO update);
	Task Delete(Guid id);
}

public class CustomerTagsService : BaseService, ICustomerTagsService
{
	public CustomerTagsService(MasterDbContext context, IMapper mapper): base(context, mapper)
	{}

	public async Task<Response<PagedList<CustomerTagDTO>>> GetAll(CustomerTagFilter filter)
	{
		var customerTags = await _context.CustomerTags
			.WhereBaseFilter(filter)
			
			.Where(e => filter.Name == null || e.Name.ToLower().Contains(filter.Name.ToLower()))
			
			.OrderByCreationDate()
			.ProjectTo<CustomerTagDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<CustomerTagDTO>>(customerTags, null, 200);
	}

	public async Task<Response<CustomerTagDTO>> GetById(Guid id)
	{
        var dto = await _context.GetByIdOrException<CustomerTag, CustomerTagDTO>(id);
		return new Response<CustomerTagDTO>(dto, null, 200);
	}

	public async Task<Response<CustomerTagDTO>> Create(CustomerTagFormDTO form)
	{
	    var dto = await _context.CreateWithMapper<CustomerTag,CustomerTagDTO>(form, _mapper);

		return new Response<CustomerTagDTO>(dto, null, 200);
	}

	public async Task Update(CustomerTagUpdateDTO update)
	{
	    await _context.UpdateWithMapperOrException<CustomerTag,CustomerTagUpdateDTO>(update, _mapper);
	}

	public async Task Delete(Guid id) =>
	    await _context.SoftDeleteOrException<CustomerTag>(id);
}
