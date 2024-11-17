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
public class GovernoratesController : BaseController
{
	private readonly IGovernoratesService _governoratesService;

	public GovernoratesController(IGovernoratesService governoratesService)
	{
		_governoratesService = governoratesService;
	}
	
	#region CRUDs
    /// <summary>
    /// Retrieves a paged list
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    /// </remarks>
	[TypeFilter(typeof(SoftDeleteAccessFilterActionFilter))]
	[HttpGet]
	public async Task<ActionResult<Response<PagedList<GovernorateDTO>>>> GetAll([FromQuery] GovernorateFilter filter) =>
		Ok(await _governoratesService.GetAll(filter));

    /// <summary>
    /// Retrieves a single instance by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    /// </remarks>
	[HttpGet("{id}")]
	public async Task<ActionResult<Response<GovernorateDTO>>> GetById(Guid id) =>
		Ok(await _governoratesService.GetById(id));
	#endregion
}
