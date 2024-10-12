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

public interface IEmployeeJobSpecificationsService
{
	Task<Response<PagedList<EmployeeJobSpecificationDTO>>> GetAll(EmployeeJobSpecificationFilter filter);
	Task<Response<EmployeeJobSpecificationDTO>> GetById(Guid id);
	Task<Response<EmployeeJobSpecificationDTO>> Create(EmployeeJobSpecificationFormDTO form);
	Task Update(EmployeeJobSpecificationUpdateDTO update);
	Task Delete(Guid id);
}

public class EmployeeJobSpecificationsService : BaseService, IEmployeeJobSpecificationsService
{
	public EmployeeJobSpecificationsService(MasterDbContext context, IMapper mapper): base(context, mapper)
	{}

	public async Task<Response<PagedList<EmployeeJobSpecificationDTO>>> GetAll(EmployeeJobSpecificationFilter filter)
	{
		var employeeJobSpecifications = await _context.EmployeeJobSpecifications
			.WhereBaseFilter(filter)
			
			.Where(e => filter.Name == null || e.Name.ToLower().Contains(filter.Name.ToLower()))
			
			.OrderByCreationDate()
			.ProjectTo<EmployeeJobSpecificationDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<EmployeeJobSpecificationDTO>>(employeeJobSpecifications, null, 200);
	}

	public async Task<Response<EmployeeJobSpecificationDTO>> GetById(Guid id)
	{
        var dto = await _context.GetByIdOrException<EmployeeJobSpecification, EmployeeJobSpecificationDTO>(id);
		return new Response<EmployeeJobSpecificationDTO>(dto, null, 200);
	}

	public async Task<Response<EmployeeJobSpecificationDTO>> Create(EmployeeJobSpecificationFormDTO form)
	{
	    var dto = await _context.CreateWithMapper<EmployeeJobSpecification,EmployeeJobSpecificationDTO>(form, _mapper);

		return new Response<EmployeeJobSpecificationDTO>(dto, null, 200);
	}

	public async Task Update(EmployeeJobSpecificationUpdateDTO update)
	{
	    await _context.UpdateWithMapperOrException<EmployeeJobSpecification,EmployeeJobSpecificationUpdateDTO>(update, _mapper);
	}

	public async Task Delete(Guid id) =>
	    await _context.SoftDeleteOrException<EmployeeJobSpecification>(id);
}
