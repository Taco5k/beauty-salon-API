#if false
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stage.Core.ActionFilters;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Services;

namespace Stage.Core.Controllers;

/// <summary>
/// Don't bother with it yet
/// </summary>
[TypeFilter(typeof(ModelValidationActionFilter))]
public class PermissionsController : BaseController
{
	private readonly IPermissionsService _permissionsService;

	public PermissionsController(IPermissionsService permissionsService)
	{
		_permissionsService = permissionsService;
	}

	#region Read
	[TypeFilter(typeof(SoftDeleteAccessFilterActionFilter))]
	[HttpGet]
	public async Task<ActionResult<Response<PagedList<PermissionDTO>>>> GetAll([FromQuery] PermissionFilter filter) =>
		Ok(await _permissionsService.GetAll(filter));

	[HttpGet("{id}")]
	public async Task<ActionResult<Response<PermissionDTO>>> GetById(Guid id) =>
		Ok(await _permissionsService.GetById(id));
	#endregion
}
#endif