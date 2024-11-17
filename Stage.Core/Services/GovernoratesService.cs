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

public interface IGovernoratesService
{
	Task<Response<PagedList<GovernorateDTO>>> GetAll(GovernorateFilter filter);
	Task<Response<GovernorateDTO>> GetById(Guid id);
}

public class GovernoratesService : BaseService, IGovernoratesService
{
	public GovernoratesService(MasterDbContext context, IMapper mapper): base(context, mapper)
	{}

	public async Task<Response<PagedList<GovernorateDTO>>> GetAll(GovernorateFilter filter)
	{
		var governorates = await _context.Governorates
			.WhereBaseFilter(filter)
			
			.Where(e => filter.Name == null || e.Name.ToLower().Contains(filter.Name.ToLower()))
			
			.OrderByCreationDate()
			.ProjectTo<GovernorateDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<GovernorateDTO>>(governorates, null, 200);
	}

	public async Task<Response<GovernorateDTO>> GetById(Guid id)
	{
        var dto = await _context.GetByIdOrException<Governorate, GovernorateDTO>(id);
		return new Response<GovernorateDTO>(dto, null, 200);
	}
}
