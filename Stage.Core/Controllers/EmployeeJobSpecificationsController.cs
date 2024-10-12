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
public class EmployeeJobSpecificationsController : BaseController
{
	private readonly IEmployeeJobSpecificationsService _employeeJobSpecificationsService;

	public EmployeeJobSpecificationsController(IEmployeeJobSpecificationsService employeeJobSpecificationsService)
	{
		_employeeJobSpecificationsService = employeeJobSpecificationsService;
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
	public async Task<ActionResult<Response<PagedList<EmployeeJobSpecificationDTO>>>> GetAll([FromQuery] EmployeeJobSpecificationFilter filter) =>
		Ok(await _employeeJobSpecificationsService.GetAll(filter));

    /// <summary>
    /// Retrieves a single instance by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    /// </remarks>
	[HttpGet("{id}")]
	public async Task<ActionResult<Response<EmployeeJobSpecificationDTO>>> GetById(Guid id) =>
		Ok(await _employeeJobSpecificationsService.GetById(id));

    /// <summary>
    /// Creates a new instance
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    /// </remarks>
	[HttpPost]
	public async Task<ActionResult<Response<EmployeeJobSpecificationDTO>>> Create([FromBody] EmployeeJobSpecificationFormDTO form) =>
		Ok(await _employeeJobSpecificationsService.Create(form));

    /// <summary>
    /// Updates an instance determined by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    /// </remarks>
	[HttpPut("{id}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Update([FromBody] EmployeeJobSpecificationUpdateDTO update, Guid id)
	{
		update.Id = id;
		await _employeeJobSpecificationsService.Update(update);
		
		return Ok();
	}

    /// <summary>
    /// Deletes an instance determined by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    /// </remarks>
	[HttpDelete("{id}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Delete(Guid id)
	{
	    await _employeeJobSpecificationsService.Delete(id);
	    return Ok();
	}
	#endregion
}
