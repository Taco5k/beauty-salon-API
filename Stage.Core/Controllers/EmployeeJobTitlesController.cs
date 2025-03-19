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
public class EmployeeJobTitlesController : BaseController
{
	private readonly IEmployeeJobTitlesService _employeeJobTitlesService;

	public EmployeeJobTitlesController(IEmployeeJobTitlesService employeeJobTitlesService)
	{
		_employeeJobTitlesService = employeeJobTitlesService;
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
    /// Creation Type
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// - BY_ANOTHER_FORM = 4
    /// </remarks>
	//[Authorize]
	[TypeFilter(typeof(SoftDeleteAccessFilterActionFilter))]
	[HttpGet]
	public async Task<ActionResult<Response<PagedList<EmployeeJobTitleDTO>>>> GetAll([FromQuery] EmployeeJobTitleFilter filter) =>
		Ok(await _employeeJobTitlesService.GetAll(filter));

    /// <summary>
    /// Retrieves a single instance by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    ///
    /// Enums
    /// ---
    /// Creation Type
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// - BY_ANOTHER_FORM = 4
    /// </remarks>
	//[Authorize]
	[HttpGet("{id}")]
	public async Task<ActionResult<Response<EmployeeJobTitleDTO>>> GetById(Guid id) =>
		Ok(await _employeeJobTitlesService.GetById(id));

	/// <summary>
	/// Creates a new instance
	/// </summary>
	/// <remarks>
	/// Required Roles: `Super Admin` `Admin`
    ///
    /// Enums
    /// ---
    /// Creation Type
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// - BY_ANOTHER_FORM = 4
	/// </remarks>
	//[Authorize(Roles = "super-admin,admin")]
	[HttpPost]
	public async Task<ActionResult<Response<EmployeeJobTitleDTO>>> Create([Required][FromBody] EmployeeJobTitleFormDTO form)
	{
		form.CreatorId = CurId;
		form.CreationType = CreationType.NORMAL_CRUD;
		return Ok(await _employeeJobTitlesService.Create(form));
	}

    /// <summary>
    /// Updates an instance determined by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    ///
    /// Enums
    /// ---
    /// Creation Type
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// - BY_ANOTHER_FORM = 4
    /// </remarks>
	//[Authorize(Roles = "super-admin,admin")]
	[HttpPut("{id}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Update([Required][FromBody] EmployeeJobTitleUpdateDTO update, Guid id)
	{
		update.Id = id;
		await _employeeJobTitlesService.Update(update);
		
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
    /// Creation Type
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
	    await _employeeJobTitlesService.Delete(id);
	    return Ok();
	}
	#endregion
}
