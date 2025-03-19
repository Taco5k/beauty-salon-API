using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stage.Core.ActionFilters;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Services;

namespace Stage.Core.Controllers;

/// <summary>
/// Overall system settings suchs as urls or restrictions
/// </summary>
public class SystemSettingsController : BaseController
{
	private readonly ISystemSettingsService _systemSettingsService;

	public SystemSettingsController(ISystemSettingsService systemSettingsService)
	{
		_systemSettingsService = systemSettingsService;
	}
	
	#region CRUDs

	/// <summary>
	/// Retrieves the system settings
	/// </summary>
	/// <remarks>
	/// Required Roles: `None`
	/// </remarks>
	[HttpGet]
	public async Task<ActionResult<Response<SystemSettingsDTO>>> Get() =>
		Ok(await _systemSettingsService.Get());

	/// <summary>
	/// Updates the system settings
	/// </summary>
	/// <remarks>
	/// Required Roles: `Super Admin` `Admin`
	/// </remarks>
	//[Authorize(Roles = "super-admin,admin")]
	[HttpPut]
	[ProducesResponseType(204)]
	public async Task<ActionResult<Response<SystemSettingsDTO>>> Update([Required] [FromBody] SystemSettingsUpdateDTO update)
	{
		await _systemSettingsService.Update(update);
		return Ok();
	}
	#endregion
}