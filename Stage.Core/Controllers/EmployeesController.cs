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
public class EmployeesController : BaseController
{
	private readonly IEmployeesService _employeesService;

	public EmployeesController(IEmployeesService employeesService)
	{
		_employeesService = employeesService;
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
	//[Authorize]
	[HttpGet]
	public async Task<ActionResult<Response<PagedList<EmployeeDTO>>>> GetAll([FromQuery] EmployeeFilter filter) =>
		Ok(await _employeesService.GetAll(filter));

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
    /// </remarks>
	//[Authorize]
	[HttpGet("{id}")]
	public async Task<ActionResult<Response<EmployeeDTO>>> GetById(Guid id) =>
		Ok(await _employeesService.GetById(id));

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
    /// </remarks>
	//[Authorize(Roles = "super-admin,admin")]
	[HttpPost]
	public async Task<ActionResult<Response<EmployeeDTO>>> Create([Required][FromBody] EmployeeFormDTO form) =>
		Ok(await _employeesService.Create(form));

    /// <summary>
    /// Updates an instance determined by its ID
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
    /// </remarks>
	//[Authorize(Roles = "super-admin,admin")]
	[HttpPut("{id}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Update([Required][FromBody] EmployeeUpdateDTO update, Guid id)
	{
		update.Id = id;
		await _employeesService.Update(update);
		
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
    /// </remarks>
	//[Authorize(Roles = "super-admin,admin")]
	[HttpDelete("{id}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Delete(Guid id)
	{
	    await _employeesService.Delete(id);
	    return Ok();
	}
	#endregion
}