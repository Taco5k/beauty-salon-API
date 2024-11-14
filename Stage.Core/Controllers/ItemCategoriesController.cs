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
public class ItemCategoriesController : BaseController
{
	private readonly IItemCategoriesService _itemCategoriesService;

	public ItemCategoriesController(IItemCategoriesService itemCategoriesService)
	{
		_itemCategoriesService = itemCategoriesService;
	}
	
	#region CRUDs
    /// <summary>
    /// Retrieves a paged list
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    /// </remarks>
	[Authorize]
	[TypeFilter(typeof(SoftDeleteAccessFilterActionFilter))]
	[HttpGet]
	public async Task<ActionResult<Response<PagedList<ItemCategoryDTO>>>> GetAll([FromQuery] ItemCategoryFilter filter) =>
		Ok(await _itemCategoriesService.GetAll(filter));

    /// <summary>
    /// Retrieves a single instance by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    /// </remarks>
	[Authorize]
	[HttpGet("{id}")]
	public async Task<ActionResult<Response<ItemCategoryDTO>>> GetById(Guid id) =>
		Ok(await _itemCategoriesService.GetById(id));

	/// <summary>
	/// Creates a new instance
	/// </summary>
	/// <remarks>
	/// Required Roles: `Super Admin` `Admin`
	///
	/// Notes:
	/// - if `depth` equals 0, then `parentId` is enforced to be `null`.
	/// </remarks>
	[Authorize(Roles = "super-admin,admin")]
	[HttpPost]
	public async Task<ActionResult<Response<ItemCategoryDTO>>> Create([Required][FromBody] ItemCategoryFormDTO form)
	{
		if (form.Depth == 0)
			form.ParentId = null;
		form.CreatorId = CurId;
		return Ok(await _itemCategoriesService.Create(form));
	}

    /// <summary>
    /// Updates an instance determined by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    /// </remarks>
	[Authorize(Roles = "super-admin,admin")]
	[HttpPut("{id}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Update([Required][FromBody] ItemCategoryUpdateDTO update, Guid id)
	{
		update.Id = id;
		await _itemCategoriesService.Update(update);
		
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
	    await _itemCategoriesService.Delete(id);
	    return Ok();
	}
	#endregion
}
