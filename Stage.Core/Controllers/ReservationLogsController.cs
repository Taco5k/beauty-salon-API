using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stage.Core.Models.DTOs;
using Stage.Core.ActionFilters;
using Stage.Core.Helpers;
using Stage.Core.Services;

namespace Stage.Core.Controllers;

/// <summary>
/// Read-Only
/// </summary>
public class ReservationLogsController : BaseController
{
	private readonly IReservationLogsService _reservationsService;

	public ReservationLogsController(IReservationLogsService reservationsService)
	{
		_reservationsService = reservationsService;
	}

	#region CRUDs

	/// <summary>
	/// Retrieves a paged list
	/// </summary>
	/// <remarks>
	/// Required Roles: `Any`
	/// </remarks>
	//[Authorize]
	[TypeFilter(typeof(SoftDeleteAccessFilterActionFilter))]
	[HttpGet]
	public async Task<ActionResult<Response<PagedList<ReservationLogDTO>>>> GetAll([FromQuery] ReservationLogFilter filter) =>
		Ok(await _reservationsService.GetAll(filter));

	/// <summary>
	/// Retrieves a single instance by its ID
	/// </summary>
	/// <remarks>
	/// Required Roles: `Any`
	/// </remarks>
	//[Authorize]
	[HttpGet("{id}")]
	public async Task<ActionResult<Response<ReservationLogDTO>>> GetById(Guid id) =>
		Ok(await _reservationsService.GetById(id));
	#endregion
}