using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Models.DTOs;
using Stage.Core.ActionFilters;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;
using Stage.Core.Services;

namespace Stage.Core.Controllers;

/// <summary>
/// Basic cruds
/// </summary>
public class CustomersController : BaseController
{
	private readonly ICustomersService _customersService;

	public CustomersController(ICustomersService customersService)
	{
		_customersService = customersService;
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
    /// Creation Type:
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// - BY_ANOTHER_FORM = 4
    /// </remarks>
	[TypeFilter(typeof(SoftDeleteAccessFilterActionFilter))]
	[Authorize]
	[HttpGet]
	public async Task<ActionResult<Response<PagedList<CustomerDTO>>>> GetAll([FromQuery] CustomerFilter filter) =>
		Ok(await _customersService.GetAll(filter));

    /// <summary>
    /// Retrieves a single instance by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    /// 
    /// Enums
    /// ---
    /// Creation Type:
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// - BY_ANOTHER_FORM = 4
    ///
    /// Gender
    /// - MALE = 0
    /// - FEMALE = 1
    /// </remarks>
	[Authorize]
	[HttpGet("{id}")]
	public async Task<ActionResult<Response<CustomerDTO>>> GetById(Guid id) =>
		Ok(await _customersService.GetById(id));

	/// <summary>
	/// Creates a new instance
	/// </summary>
	/// <remarks>
	/// Required Roles: `Any`
    /// 
    /// Enums
    /// ---
    /// Creation Type:
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// - BY_ANOTHER_FORM = 4
    ///
    /// Gender
    /// - MALE = 0
    /// - FEMALE = 1
	/// </remarks>
	[Authorize]
	[HttpPost]
	public async Task<ActionResult<Response<CustomerDTO>>> Create([Required][FromBody] CustomerFormDTO form)
	{
		form.CreatorId = CurId;
		form.CreationType = CreationType.NORMAL_CRUD;
		return Ok(await _customersService.Create(form));
	}

    /// <summary>
    /// Updates an instance determined by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    /// 
    /// Enums
    /// ---
    /// Creation Type:
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// - BY_ANOTHER_FORM = 4
    ///
    /// Gender
    /// - MALE = 0
    /// - FEMALE = 1
    /// </remarks>
	[Authorize]
	[HttpPut("{id}")]
	[ProducesResponseType(204)]
	public async Task<IActionResult> Update([Required][FromBody] CustomerUpdateDTO update, Guid id)
	{
		update.Id = id;
		await _customersService.Update(update);
		
		return Ok();
	}

    /// <summary>
    /// Deletes an instance determined by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    /// 
    /// Enums
    /// ---
    /// Creation Type:
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// - BY_ANOTHER_FORM = 4
    ///
    /// Gender
    /// - MALE = 0
    /// - FEMALE = 1
    /// </remarks>
	[Authorize(Roles = "super-admin,admin")]
	[HttpDelete("{id}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Delete(Guid id)
	{
	    await _customersService.Delete(id);
	    return Ok();
	}
	#endregion

	#region Wallet

	/// <summary>
	/// Add amount to a customer wallet
	/// </summary>
	/// <remarks>
	/// Required Roles: `Any`
	/// </remarks>
	[Authorize]
	[HttpPost("{id}/wallet/{amount}")]
	public async Task<IActionResult> AddToWallet(Guid id, decimal amount)
	{
		await _customersService.AddToWallet(id, amount);
		return Ok();
	}

	/// <summary>
	/// Retrieves a paged list
	/// </summary>
	/// <remarks>
	/// Required Roles: `Any`
	///
	/// Enums
	/// ---
	/// Action
    /// - ADD = 0
    /// - PAY = 2
	/// </remarks>
	[Authorize]
	[HttpGet("{id}/wallet/logs")]
	public async Task<ActionResult<CustomerWalletLogDTO>> GetWalletLogs(Guid id,
		[FromQuery] CustomerWalletLogFilter filter)
	{
		filter.CustomerId = id;
		return Ok(await _customersService.GetCustomerWalletLogs(filter));
	}
	#endregion

	#region Whatsapp
	/// <summary>
	/// Sends a qr to the customers phone number
	/// </summary>
	/// <remarks>
	/// Required Roles: `Any`
	///
	/// Notes:
	/// - This feature is just a placeholder for now
	/// </remarks>
	[Authorize]
	[HttpPost("{id}/send-qr")]
	public async Task<IActionResult> SendQr() => Ok();
	#endregion
}