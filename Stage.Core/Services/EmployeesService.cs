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

public interface IEmployeesService
{
	#region CRUDs
	Task<Response<PagedList<EmployeeDTO>>> GetAll(EmployeeFilter filter);
	Task<Response<EmployeeDTO>> GetById(Guid id);
	Task<Response<EmployeeDTO>> Create(EmployeeFormDTO form);
	Task Update(EmployeeUpdateDTO update);
	Task Delete(Guid id);
	#endregion

	#region ERP
	//Task SyncAll();
	#endregion
}

public class EmployeesService : BaseService, IEmployeesService
{
	public EmployeesService(MasterDbContext context, IMapper mapper): base(context, mapper)
	{}

	#region CRUDs
	public async Task<Response<PagedList<EmployeeDTO>>> GetAll(EmployeeFilter filter)
	{
		var employees = await _context.Employees
			.WhereBaseFilter(filter)
			
			.Where(e => filter.ItemCategoryId == null || e.ItemCategoryId == filter.ItemCategoryId)
			.Where(e => filter.ItemId == null || e.Groups.Any(e => e.Items.Any(e => e.Id == filter.ItemId)))
			
			.Where(e => filter.Name == null || e.Name.ToLower().Contains(filter.Name.ToLower()))
			.Where(e => filter.Phone == null || e.Phone.Contains(filter.Phone.ToLower()))
			.Where(e => filter.Email == null || e.Email.ToLower().Contains(filter.Email.ToLower()))
			
			.Where(e => filter.Gender == null || e.Gender == filter.Gender)
			
			.Where(e => filter.MinSalary == null || e.Salary >= filter.MinSalary)
			.Where(e => filter.MaxSalary == null || e.Salary <= filter.MaxSalary)
			
			.Where(e => filter.NameOrPhone == null || e.Name.ToLower().Contains(filter.NameOrPhone) || e.Phone.ToLower().Contains(filter.NameOrPhone))
			
			.OrderByCreationDate()
			.ProjectTo<EmployeeDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<EmployeeDTO>>(employees, null, 200);
	}

	public async Task<Response<EmployeeDTO>> GetById(Guid id)
	{
        var dto = await _context.GetByIdOrException<Employee, EmployeeDTO>(id);
		return new Response<EmployeeDTO>(dto, null, 200);
	}

	public async Task<Response<EmployeeDTO>> Create(EmployeeFormDTO form)
	{
		await _context.EnsureEntityExists<EmployeeJobTitle>(form.JobTitleId, "Job title not found");
		await _context.EnsureEntityExists<ItemCategory>(form.ItemCategoryId, "Item category not found");
		await _context.EnsureEntitiesIdsExists<EmployeeJobSpecification>(form.JobSpecificationsIds, "Job specification not found");
		await _context.EnsureEntitiesIdsExists<EmployeesGroup>(form.GroupsIds, "Employee group not found");

		form.Serial = await _context.GetNextEmployeeSerial();

		var employee = _mapper.Map<Employee>(form, opts: opts => opts.Items["DbContext"] = _context);
		await _context.AddAsync(employee);
		//employee.FrappeId = await FrappeClient.Sync(_mapper.Map<EmployeeDTOFrappe>(employee), "Employee");
		await _context.SaveChangesAsync();

		var dto = await _context.GetById<Employee, EmployeeDTO>(employee.Id);

		return new Response<EmployeeDTO>(dto, null, 200);
	}

	public async Task Update(EmployeeUpdateDTO update)
	{
		await _context.EnsureEntityExists<EmployeeJobTitle>(update.JobTitleId, "Job title not found");
		await _context.EnsureEntityExists<ItemCategory>(update.ItemCategoryId, "Item category not found");
		await _context.EnsureEntitiesIdsExists<EmployeeJobSpecification>(update.JobSpecificationsIds, "Employee job specification not found");
		await _context.EnsureEntitiesIdsExists<EmployeesGroup>(update.GroupsIds, "Employee group not found");

		var employee = await _context.GetOrException<Employee>(e => e.Id == update.Id,
			includes: e => e.Include(e => e.JobSpecifications)
				.Include(e => e.Groups),
			"Employee not found");
		_mapper.Map(update, employee, opts => opts.Items["DbContext"] = _context);

		_context.Update(employee);
		// //employee.FrappeId = await FrappeClient.Sync(
		// 	_mapper.Map<EmployeeDTOFrappe>(employee),
		// 	"Employee",
		// 	employee.FrappeId
		// 	);
		_context.Update(employee);
		await _context.SaveChangesAsync();
	}

	public async Task Delete(Guid id) => await _context.SoftDeleteOrException<Employee>(id);
	#endregion

	// #region ERP
	// public async Task SyncAll()
	// {
	// 	var employeesToSync = await _context.Employees
	// 		.Where(e => !e.IsDeleted)
	// 		.ToListAsync();
	// 	foreach (var employee in employeesToSync)
	// 	{
	// 		employee.FrappeId = await FrappeClient.Sync(
	// 			_mapper.Map<EmployeeDTOFrappe>(employee),
	// 			"Employee",
	// 			employee.FrappeId
	// 		);
	// 		_context.Update(employee);
	// 		await _context.SaveChangesAsync();
	// 	}
	// }
	// #endregion
}
