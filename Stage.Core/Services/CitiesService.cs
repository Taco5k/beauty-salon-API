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

public interface ICitiesService
{
	Task<Response<PagedList<CityDTO>>> GetAll(CityFilter filter);
	Task<Response<CityDTO>> GetById(Guid id);
}

public class CitiesService : BaseService, ICitiesService
{
	public CitiesService(MasterDbContext context, IMapper mapper): base(context, mapper)
	{}

	public async Task<Response<PagedList<CityDTO>>> GetAll(CityFilter filter)
	{
		var cities = await _context.Cities
			.WhereBaseFilter(filter)
			
			.Where(e => filter.GovernorateId == null || e.GovernorateId == filter.GovernorateId)
			
			.Where(e => filter.Name == null || e.Name.ToLower().Contains(filter.Name.ToLower()))
			
			.OrderByCreationDate()
			.ProjectTo<CityDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<CityDTO>>(cities, null, 200);
	}

	public async Task<Response<CityDTO>> GetById(Guid id)
	{
        var dto = await _context.GetByIdOrException<City, CityDTO>(id);
		return new Response<CityDTO>(dto, null, 200);
	}
}
