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
public class CustomerTagsController : BaseController
{
	private readonly ICustomerTagsService _customerTagsService;

	public CustomerTagsController(ICustomerTagsService customerTagsService)
	{
		_customerTagsService = customerTagsService;
	}
	
	#region CRUDs
    /// <summary>
    /// Retrieves a paged list
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    /// </remarks>
	[Authorize(Roles = "super-admin,admin")]
	[TypeFilter(typeof(SoftDeleteAccessFilterActionFilter))]
	[HttpGet]
	public async Task<ActionResult<Response<PagedList<CustomerTagDTO>>>> GetAll([FromQuery] CustomerTagFilter filter) =>
		Ok(await _customerTagsService.GetAll(filter));

    /// <summary>
    /// Retrieves a single instance by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    /// </remarks>
	[Authorize(Roles = "super-admin,admin")]
	[HttpGet("{id}")]
	public async Task<ActionResult<Response<CustomerTagDTO>>> GetById(Guid id) =>
		Ok(await _customerTagsService.GetById(id));

    /// <summary>
    /// Creates a new instance
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    /// </remarks>
	[Authorize(Roles = "super-admin,admin")]
	[HttpPost]
	public async Task<ActionResult<Response<CustomerTagDTO>>> Create([Required][FromBody] CustomerTagFormDTO form) =>
		Ok(await _customerTagsService.Create(form));

    /// <summary>
    /// Updates an instance determined by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin
    /// </remarks>
	[Authorize(Roles = "super-admin,admin")]
	[HttpPut("{id}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Update([Required][FromBody] CustomerTagUpdateDTO update, Guid id)
	{
		update.Id = id;
		await _customerTagsService.Update(update);
		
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
	    await _customerTagsService.Delete(id);
	    return Ok();
	}
	#endregion
}