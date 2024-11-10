using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stage.Core.Models.DTOs;
using Stage.Core.ActionFilters;
using Stage.Core.Helpers;
using Stage.Core.Models.Entities;
using Stage.Core.Services;

namespace Stage.Core.Controllers;

/// <summary>
/// Basic cruds and OPS
/// </summary>
public class ReservationsController : BaseController
{
	private readonly IReservationsService _reservationsService;

	public ReservationsController(IReservationsService reservationsService)
	{
		_reservationsService = reservationsService;
	}
	
	#region CRUDs
    /// <summary>
    /// Retrieves a paged list
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    ///
    /// Enums
    /// ---
    /// State:
    /// - PENDING = 0
    /// - WAITING = 2
    /// - PROCESSING = 4
    /// - DONE = 100
    /// - CANCELED = 102
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
    /// </remarks>
	[Authorize]
	[TypeFilter(typeof(SoftDeleteAccessFilterActionFilter))]
	[HttpGet]
	public async Task<ActionResult<Response<PagedList<ReservationDTO>>>> GetAll([FromQuery] ReservationFilter filter) =>
		Ok(await _reservationsService.GetAll(filter));

    /// <summary>
    /// Retrieves a single instance by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    ///
    /// Enums
    /// ---
    /// State:
    /// - PENDING = 0
    /// - WAITING = 2
    /// - PROCESSING = 4
    /// - DONE = 100
    /// - CANCELED = 102
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
    /// </remarks>
	[Authorize]
	[HttpGet("{id}")]
	public async Task<ActionResult<Response<ReservationDTO>>> GetById(Guid id) =>
		Ok(await _reservationsService.GetById(id));

	/// <summary>
	/// Creates a new instance
	/// </summary>
	/// <remarks>
	/// Required Roles: `Super Admin` `Rec`
	///
	/// Notes:
	/// - `newCustomer` will be used when not null
	/// - `dateEnd` must be greater or equal to `dateStart`.
    ///
    /// Enums
    /// ---
    /// State:
    /// - PENDING = 0
    /// - WAITING = 2
    /// - PROCESSING = 4
    /// - DONE = 100
    /// - CANCELED = 102
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
	/// </remarks>
	[Authorize(Roles = "super-admin,rec")]
	[HttpPost]
	public async Task<ActionResult<Response<ReservationDTO>>> Create([Required][FromBody] ReservationFormDTO form)
	{
		form.CreatorId = CurId;
		if (form.NewCustomer != null)
		{
			form.NewCustomer.CreatorId = CurId;
			form.NewCustomer.CreationType = CreationType.BY_ANOTHER_FORM;
		}

		if (form.Duration != null)
			form.DateEnd = form.DateStart.AddSeconds(form.Duration.Value);
		
		return Ok(await _reservationsService.Create(form));
	}

    /// <summary>
    /// Updates an instance determined by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Rec`
    ///
    /// Enums
    /// ---
    /// State:
    /// - PENDING = 0
    /// - WAITING = 2
    /// - PROCESSING = 4
    /// - DONE = 100
    /// - CANCELED = 102
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
    /// </remarks>
	[Authorize(Roles = "super-admin,rec")]
	[HttpPut("{id}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Update([Required][FromBody] ReservationUpdateDTO update, Guid id)
	{
		update.Id = id;
		await _reservationsService.Update(update);
		
		return Ok();
	}
	#endregion

	/// <summary>
	/// Creates new instances
	/// </summary>
	/// <remarks>
	/// Required Roles: `Super Admin` `Rec`
	///
	/// Notes:
	/// - `newCustomer` will be used when not null
	/// - `dateEnd` must be greater or equal to `dateStart`.
    ///
    /// Enums
    /// ---
    /// State:
    /// - PENDING = 0
    /// - WAITING = 2
    /// - PROCESSING = 4
    /// - DONE = 100
    /// - CANCELED = 102
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
	/// </remarks>
	[Authorize(Roles = "super-admin,rec")]
	[HttpPost("bulk")]
	public async Task<IActionResult> CreateBulk([Required][FromBody] List<ReservationFormDTO> forms)
	{
		foreach (var form in forms)
		{
			form.CreatorId = CurId;
			if (form.NewCustomer != null)
			{
				form.NewCustomer.CreatorId = CurId;
				form.NewCustomer.CreationType = CreationType.BY_ANOTHER_FORM;
			}

			if (form.Duration != null)
				form.DateEnd = form.DateStart.AddSeconds(form.Duration.Value);
		}

		return Ok();
	}
	
	/// <summary>
	/// Act upon a reservation, e.g. canceling it
	/// </summary>
	/// <remarks>
	/// Required Roles: `Super Admin` `Rec`
	/// 
    /// Enums
    /// ---
    /// State:
    /// - PENDING = 0
    /// - WAITING = 2
    /// - PROCESSING = 4
    /// - DONE = 100
    /// - CANCELED = 102
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
    ///
    /// Action:
    /// - CANCEL = 0
    /// - SET_WAITING = 2
    /// - SET_PROCESSING = 4
    /// - SET_DONE = 6
	/// </remarks>
	[Authorize(Roles = "super-admin,rec")]
	[HttpPut("{id}/act")]
	public async Task<IActionResult> Act(Guid id, [Required] ReservationActionForm actionForm)
	{
		actionForm.Id = id;
		actionForm.ActorId = CurId;
		await _reservationsService.Act(actionForm);
		return Ok();
	}
}
