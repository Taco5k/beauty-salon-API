using AutoMapper;
using AutoMapper.QueryableExtensions;
using Stage.Core.Models.DTOs;
using Stage.Core.Data;
using Stage.Core.Extensions;
using Stage.Core.Helpers;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services;

public interface ICustomersService
{
	Task<Response<PagedList<CustomerDTO>>> GetAll(CustomerFilter filter);
	Task<Response<CustomerDTO>> GetById(Guid id);
	Task<Response<CustomerDTO>> Create(CustomerFormDTO form);
	Task Update(CustomerUpdateDTO update);
	Task Delete(Guid id);
}

public class CustomersService : BaseService, ICustomersService
{
	public CustomersService(MasterDbContext context, IMapper mapper): base(context, mapper)
	{}

	public async Task<Response<PagedList<CustomerDTO>>> GetAll(CustomerFilter filter)
	{
		var customers = await _context.Customers
			.WhereBaseFilter(filter)
			.OrderByCreationDate()
			.ProjectTo<CustomerDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<CustomerDTO>>(customers, null, 200);
	}

	public async Task<Response<CustomerDTO>> GetById(Guid id)
	{
        var dto = await _context.GetByIdOrException<Customer, CustomerDTO>(id);
		return new Response<CustomerDTO>(dto, null, 200);
	}

	public async Task<Response<CustomerDTO>> Create(CustomerFormDTO form)
	{
	    var dto = await _context.CreateWithMapper<Customer,CustomerDTO>(form, _mapper);

		return new Response<CustomerDTO>(dto, null, 200);
	}

	public async Task Update(CustomerUpdateDTO update)
	{
	    await _context.UpdateWithMapperOrException<Customer,CustomerUpdateDTO>(update, _mapper);
	}

	public async Task Delete(Guid id) =>
	    await _context.SoftDeleteOrException<Customer>(id);
}
