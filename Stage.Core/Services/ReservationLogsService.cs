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

public interface IReservationLogsService
{
	Task<Response<PagedList<ReservationLogDTO>>> GetAll(ReservationLogFilter filter);
	Task<Response<ReservationLogDTO>> GetById(Guid id);
}

public class ReservationLogsService : BaseService, IReservationLogsService
{
	public ReservationLogsService(MasterDbContext context, IMapper mapper): base(context, mapper)
	{}

	public async Task<Response<PagedList<ReservationLogDTO>>> GetAll(ReservationLogFilter filter)
	{
		var reservationLogs = await _context.ReservationLogs
			.WhereBaseFilter(filter)
			
			.Where(e => filter.ReservationId == null || e.ReservationId == filter.ReservationId)
			
			.OrderByCreationDate()
			.ProjectTo<ReservationLogDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<ReservationLogDTO>>(reservationLogs, null, 200);
	}

	public async Task<Response<ReservationLogDTO>> GetById(Guid id)
	{
        var dto = await _context.GetByIdOrException<ReservationLog, ReservationLogDTO>(id);
		return new Response<ReservationLogDTO>(dto, null, 200);
	}
}
