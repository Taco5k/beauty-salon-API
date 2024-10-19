using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Models.DTOs;
using Stage.Core.ActionFilters;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Services;

namespace Stage.Core.Controllers;

/// <summary>
/// Basic cruds
/// </summary>
public class ReservationTagsController : BaseController
{
	private readonly IReservationTagsService _reservationTagsService;

	public ReservationTagsController(IReservationTagsService reservationTagsService)
	{
		_reservationTagsService = reservationTagsService;
	}
	
	#region CRUDs
    /// <summary>
    /// Retrieves a paged list
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    /// </remarks>
	[Authorize]
	[TypeFilter(typeof(SoftDeleteAccessFilterActionFilter))]
	[HttpGet]
	public async Task<ActionResult<Response<PagedList<ReservationTagDTO>>>> GetAll([FromQuery] ReservationTagFilter filter) =>
		Ok(await _reservationTagsService.GetAll(filter));

    /// <summary>
    /// Retrieves a single instance by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    /// </remarks>
	[Authorize]
	[HttpGet("{id}")]
	public async Task<ActionResult<Response<ReservationTagDTO>>> GetById(Guid id) =>
		Ok(await _reservationTagsService.GetById(id));

    /// <summary>
    /// Creates a new instance
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    /// </remarks>
	[Authorize(Roles = "super-admin,admin")]
	[HttpPost]
	public async Task<ActionResult<Response<ReservationTagDTO>>> Create([Required][FromBody] ReservationTagFormDTO form) =>
		Ok(await _reservationTagsService.Create(form));

    /// <summary>
    /// Updates an instance determined by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    /// </remarks>
	[Authorize(Roles = "super-admin,admin")]
	[HttpPut("{id}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Update([Required][FromBody] ReservationTagUpdateDTO update, Guid id)
	{
		update.Id = id;
		await _reservationTagsService.Update(update);
		
		return Ok();
	}

    /// <summary>
    /// Deletes an instance determined by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    /// </remarks>
	[Authorize(Roles = "super-admin,admin")]
	[HttpDelete("{id}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Delete(Guid id)
	{
	    await _reservationTagsService.Delete(id);
	    return Ok();
	}
	#endregion
}
