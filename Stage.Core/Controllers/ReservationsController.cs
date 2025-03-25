using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stage.Core.Models.DTOs;
using Stage.Core.ActionFilters;
using Stage.Core.Helpers;
using Stage.Core.Models.Entities;
using Stage.Core.Services;
using Task = DocumentFormat.OpenXml.Office2021.DocumentTasks.Task;

namespace Stage.Core.Controllers;

/// <summary>
/// Basic cruds and OPS
/// </summary>
public class ReservationsController : BaseController
{
	private readonly IReservationsService _reservationsService;
	private readonly IQrSenderService _qrSenderService;

	public ReservationsController(IReservationsService reservationsService, IQrSenderService qrSenderService)
	{
		_reservationsService = reservationsService;
		_qrSenderService = qrSenderService;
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
    /// - CONFIRMED = 1000
    /// - REACHED = 1002
    /// - REACHED_LATE = 1004
    /// - NOT_REACHED = 1006
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
    ///
    /// Referral
    /// - FACEBOOK = 0
    /// - INSTAGRAM = 2
    /// - REC_A = 4
    /// - REC_B = 6
    /// - REC_C = 8
    /// - PHONE_A = 10
    /// - PHONE_B = 12
    /// - PHONE_C = 14
    /// - DUMMY = 69
    /// </remarks>
	//[Authorize]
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
    /// - CONFIRMED = 1000
    /// - REACHED = 1002
    /// - REACHED_LATE = 1004
    /// - NOT_REACHED = 1006
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
    ///
    /// Referral
    /// - FACEBOOK = 0
    /// - INSTAGRAM = 2
    /// - REC_A = 4
    /// - REC_B = 6
    /// - REC_C = 8
    /// - PHONE_A = 10
    /// - PHONE_B = 12
    /// - PHONE_C = 14
    /// - DUMMY = 69
    /// </remarks>
	//[Authorize]
	[HttpGet("{id}")]
	public async Task<ActionResult<Response<ReservationDTO>>> GetById(Guid id) =>
		Ok(await _reservationsService.GetById(id));

	/// <summary>
	/// Creates a new instance
	/// </summary>
	/// <remarks>
	/// Required Roles: `Super Admin` `Admin` `Rec`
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
    /// - CONFIRMED = 1000
    /// - REACHED = 1002
    /// - REACHED_LATE = 1004
    /// - NOT_REACHED = 1006
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
    ///
    /// Referral
    /// - FACEBOOK = 0
    /// - INSTAGRAM = 2
    /// - REC_A = 4
    /// - REC_B = 6
    /// - REC_C = 8
    /// - PHONE_A = 10
    /// - PHONE_B = 12
    /// - PHONE_C = 14
    /// - DUMMY = 69
	/// </remarks>
	//[Authorize(Roles = "super-admin,admin,rec")]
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
			form.DateEnd = form.DateStart.AddMinutes(form.Duration.Value);
		
		return Ok(await _reservationsService.Create(form));
	}

    /// <summary>
    /// Updates an instance determined by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin` `Rec`
    ///
    /// Enums
    /// ---
    /// State:
    /// - PENDING = 0
    /// - WAITING = 2
    /// - PROCESSING = 4
    /// - DONE = 100
    /// - CANCELED = 102
    /// - CONFIRMED = 1000
    /// - REACHED = 1002
    /// - REACHED_LATE = 1004
    /// - NOT_REACHED = 1006
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
    ///
    /// Referral
    /// - FACEBOOK = 0
    /// - INSTAGRAM = 2
    /// - REC_A = 4
    /// - REC_B = 6
    /// - REC_C = 8
    /// - PHONE_A = 10
    /// - PHONE_B = 12
    /// - PHONE_C = 14
    /// - DUMMY = 69
    /// </remarks>
	//[Authorize(Roles = "super-admin,admin,rec")]
	[HttpPut("{id}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Update([Required][FromBody] ReservationUpdateDTO update, Guid id)
	{
		update.Id = id;
		update.ActorId = CurId;
		
		await _reservationsService.Update(update);
		
		return Ok();
	}
	#endregion

	#region Create Bulk

	/// <summary>
	/// Creates new instances
	/// </summary>
	/// <remarks>
	/// Required Roles: `Super Admin` `Admin` `Rec`
	///
	/// Notes:
	/// - `newCustomer` will be used when not null
	/// - `dateEnd` must be greater or equal to `dateStart`.
	///
	/// Returns: the customer qr code
    ///
    /// Enums
    /// ---
    /// State:
    /// - PENDING = 0
    /// - WAITING = 2
    /// - PROCESSING = 4
    /// - DONE = 100
    /// - CANCELED = 102
    /// - CONFIRMED = 1000
    /// - REACHED = 1002
    /// - REACHED_LATE = 1004
    /// - NOT_REACHED = 1006
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
    ///
    /// Referral
    /// - FACEBOOK = 0
    /// - INSTAGRAM = 2
    /// - REC_A = 4
    /// - REC_B = 6
    /// - REC_C = 8
    /// - PHONE_A = 10
    /// - PHONE_B = 12
    /// - PHONE_C = 14
    /// - DUMMY = 69
	/// </remarks>
	//[Authorize(Roles = "super-admin,admin,rec")]
	[HttpPost("bulk")]
	public async Task<ActionResult<Response<CustomerDTO>>> CreateBulk([Required][FromBody] ReservationFormBulkDTO form)
	{
		if (form.NewCustomer != null)
		{
			form.NewCustomer.CreatorId = CurId;
			form.NewCustomer.CreationType = CreationType.BY_ANOTHER_FORM;
		}
		form.CreatorId = CurId;
		
		return Ok(await _reservationsService.CreateBulk(form));
	}
	
	#endregion

	#region Actions
	/// <summary>
	/// Act upon a reservation, e.g. canceling it
	/// </summary>
	/// <remarks>
	/// Required Roles: `Super Admin` `Admin` `Rec`
	/// 
    /// Enums
    /// ---
    /// State:
    /// - PENDING = 0
    /// - WAITING = 2
    /// - PROCESSING = 4
    /// - DONE = 100
    /// - CANCELED = 102
    /// - CONFIRMED = 1000
    /// - REACHED = 1002
    /// - REACHED_LATE = 1004
    /// - NOT_REACHED = 1006
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
    ///
    /// Referral
    /// - FACEBOOK = 0
    /// - INSTAGRAM = 2
    /// - REC_A = 4
    /// - REC_B = 6
    /// - REC_C = 8
    /// - PHONE_A = 10
    /// - PHONE_B = 12
    /// - PHONE_C = 14
    /// - DUMMY = 69
	/// </remarks>
	//[Authorize(Roles = "super-admin,admin,rec")]
	[HttpPut("{id}/{state:int}")]
	public async Task<IActionResult> Act(Guid id, ReservationState state)
	{
		await _reservationsService.SetState(id, state, CurId);
		return Ok();
	}
	
	#endregion

	#region Send Qr

	/// <summary>
	/// Sends the reservation details and qr through whatsapp
	/// </summary>
	/// <remarks>
	/// Required Roles: `Any`
	/// </remarks>
	//[Authorize]
	[HttpPost("{id}/send-sms")]
	public async Task<IActionResult> SendQr(Guid id)
	{
		await _qrSenderService.SendReservationQr(id);
		return Ok();
	}

	#endregion
	//[Authorize(Roles = "super-admin,admin,rec")]
	[HttpGet("employes-reservation-count")]
	public async Task<ActionResult<Response<List<EmployesReservationCountDTO>>>> GetEmployesReservationCount([FromQuery] ReservationCountFilter filter) =>
		Ok(await _reservationsService.GetEmployeesReservationsCount(filter));
	//[Authorize(Roles = "super-admin,admin,rec")]
	[HttpGet("categories-reservation-count")]
	public async Task<ActionResult<Response<List<CategoriesReservationCountDTO>>>> GetCategoriesReservationCount([FromQuery] ReservationCountFilter filter) =>
		Ok(await _reservationsService.GetCategoriesReservationsCount(filter));
	
	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete(Guid id)
	{
		await _reservationsService.Delete(id);
		return Ok();
	}
	
}