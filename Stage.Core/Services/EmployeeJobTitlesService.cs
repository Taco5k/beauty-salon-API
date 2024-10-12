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

public interface IEmployeeJobTitlesService
{
	Task<Response<PagedList<EmployeeJobTitleDTO>>> GetAll(EmployeeJobTitleFilter filter);
	Task<Response<EmployeeJobTitleDTO>> GetById(Guid id);
	Task<Response<EmployeeJobTitleDTO>> Create(EmployeeJobTitleFormDTO form);
	Task Update(EmployeeJobTitleUpdateDTO update);
	Task Delete(Guid id);
}

public class EmployeeJobTitlesService : BaseService, IEmployeeJobTitlesService
{
	public EmployeeJobTitlesService(MasterDbContext context, IMapper mapper): base(context, mapper)
	{}

	public async Task<Response<PagedList<EmployeeJobTitleDTO>>> GetAll(EmployeeJobTitleFilter filter)
	{
		var employeeJobTitles = await _context.EmployeeJobTitles
			.WhereBaseFilter(filter)
			
			.Where(e => filter.Name == null || e.Name.ToLower().Contains(filter.Name.ToLower()))
			
			.OrderByCreationDate()
			.ProjectTo<EmployeeJobTitleDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<EmployeeJobTitleDTO>>(employeeJobTitles, null, 200);
	}

	public async Task<Response<EmployeeJobTitleDTO>> GetById(Guid id)
	{
        var dto = await _context.GetByIdOrException<EmployeeJobTitle, EmployeeJobTitleDTO>(id);
		return new Response<EmployeeJobTitleDTO>(dto, null, 200);
	}

	public async Task<Response<EmployeeJobTitleDTO>> Create(EmployeeJobTitleFormDTO form)
	{
	    var dto = await _context.CreateWithMapper<EmployeeJobTitle,EmployeeJobTitleDTO>(form, _mapper);

		return new Response<EmployeeJobTitleDTO>(dto, null, 200);
	}

	public async Task Update(EmployeeJobTitleUpdateDTO update)
	{
	    await _context.UpdateWithMapperOrException<EmployeeJobTitle,EmployeeJobTitleUpdateDTO>(update, _mapper);
	}

	public async Task Delete(Guid id) =>
	    await _context.SoftDeleteOrException<EmployeeJobTitle>(id);
}
