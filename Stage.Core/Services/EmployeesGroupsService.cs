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

public interface IEmployeesGroupsService
{
	Task<Response<PagedList<EmployeesGroupDTO>>> GetAll(EmployeesGroupFilter filter);
	Task<Response<EmployeesGroupDTO>> GetById(Guid id);
	Task<Response<EmployeesGroupDTO>> Create(EmployeesGroupFormDTO form);
	Task Update(EmployeesGroupUpdateDTO update);
	Task Delete(Guid id);
}

public class EmployeesGroupsService : BaseService, IEmployeesGroupsService
{
	public EmployeesGroupsService(MasterDbContext context, IMapper mapper): base(context, mapper)
	{}

	public async Task<Response<PagedList<EmployeesGroupDTO>>> GetAll(EmployeesGroupFilter filter)
	{
		var employeesGroups = await _context.EmployeesGroups
			.WhereBaseFilter(filter)
			
			.Where(e => filter.Name == null || e.Name.ToLower().Contains(filter.Name.ToLower()))
			
			.Where(e => filter.EmployeesIds == null || e.Employees.Any(emp => filter.EmployeesIds.Contains(emp.Id)))
			.Where(e => filter.ItemsIds == null || e.Items.Any(emp => filter.ItemsIds.Contains(emp.Id)))
			
			.OrderByCreationDate()
			.ProjectTo<EmployeesGroupDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<EmployeesGroupDTO>>(employeesGroups, null, 200);
	}

	public async Task<Response<EmployeesGroupDTO>> GetById(Guid id)
	{
        var dto = await _context.GetByIdOrException<EmployeesGroup, EmployeesGroupDTO>(id);
		return new Response<EmployeesGroupDTO>(dto, null, 200);
	}

	public async Task<Response<EmployeesGroupDTO>> Create(EmployeesGroupFormDTO form)
	{
		await _context.EnsureEntitiesIdsExists<Employee>(form.EmployeesIds, "One of the employees was not found");
		await _context.EnsureEntitiesIdsExists<Item>(form.ItemsIds, "One of the items was not found");

		var empGroup = _mapper.Map<EmployeesGroup>(form, opts => opts.Items["DbContext"] = _context);
		await _context.AddAsync(empGroup);
		await _context.SaveChangesAsync();

		var dto = await _context.GetById<EmployeesGroup,EmployeesGroupDTO>(empGroup.Id);

		return new Response<EmployeesGroupDTO>(dto, null, 200);
	}

	public async Task Update(EmployeesGroupUpdateDTO update)
	{
		await _context.EnsureEntitiesIdsExists<Employee>(update.EmployeesIds, "One of the employees was not found");
		await _context.EnsureEntitiesIdsExists<Item>(update.ItemsIds, "One of the items was not found");

		var empGroup = await _context.GetByIdOrException<EmployeesGroup>(
			update.Id,
			i => i
				.Include(e => e.Employees)
				.Include(e => e.Items));
		_mapper.Map(update, empGroup, opt => opt.Items["DbContext"] = _context);

		_context.Update(empGroup);
		await _context.SaveChangesAsync();
	}

	public async Task Delete(Guid id) =>
	    await _context.SoftDeleteOrException<EmployeesGroup>(id);
}
