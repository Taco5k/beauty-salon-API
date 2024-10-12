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
public class ItemsController : BaseController
{
	private readonly IItemsService _itemsService;

	public ItemsController(IItemsService itemsService)
	{
		_itemsService = itemsService;
	}
	
	#region CRUDs
    /// <summary>
    /// Retrieves a paged list
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    ///
    /// Enums
    /// ---
    /// Creation Type
    /// - SEEDED = 0
    /// - NORMAL_CURD = 2
    /// - BY_ANOTHER_FORM = 4
    ///
    /// Type
    /// - SERVICE = 0
    /// - PRODUCT = 2
    ///
    /// State
    /// - ACTIVE = 0
    /// - FROZEN = 2
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
    /// </remarks>
	[Authorize(Roles = "super-admin,admin")]
	[TypeFilter(typeof(SoftDeleteAccessFilterActionFilter))]
	[HttpGet]
	public async Task<ActionResult<Response<PagedList<ItemDTO>>>> GetAll([FromQuery] ItemFilter filter) =>
		Ok(await _itemsService.GetAll(filter));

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
    /// - NORMAL_CURD = 2
    /// - BY_ANOTHER_FORM = 4
    ///
    /// Type
    /// - SERVICE = 0
    /// - PRODUCT = 2
    ///
    /// State
    /// - ACTIVE = 0
    /// - FROZEN = 2
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
    /// </remarks>
	[HttpGet("{id}")]
	public async Task<ActionResult<Response<ItemDTO>>> GetById(Guid id) =>
		Ok(await _itemsService.GetById(id));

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
    /// - NORMAL_CURD = 2
    /// - BY_ANOTHER_FORM = 4
    ///
    /// Type
    /// - SERVICE = 0
    /// - PRODUCT = 2
    ///
    /// State
    /// - ACTIVE = 0
    /// - FROZEN = 2
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
	/// </remarks>
	[Authorize(Roles = "super-admin,admin")]
	[HttpPost]
	public async Task<ActionResult<Response<ItemDTO>>> Create([FromBody] ItemFormDTO form)
	{
		form.CreatorId = CurId;
		form.CreationType = ItemCreationType.NORMAL_CURD;
		return Ok(await _itemsService.Create(form));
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
    /// - NORMAL_CURD = 2
    /// - BY_ANOTHER_FORM = 4
    ///
    /// Type
    /// - SERVICE = 0
    /// - PRODUCT = 2
    ///
    /// State
    /// - ACTIVE = 0
    /// - FROZEN = 2
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
    /// </remarks>
	[Authorize]
	[HttpPut("{id}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Update([FromBody] ItemUpdateDTO update, Guid id)
	{
		update.Id = id;
		await _itemsService.Update(update);
		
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
    /// - NORMAL_CURD = 2
    /// - BY_ANOTHER_FORM = 4
    ///
    /// Type
    /// - SERVICE = 0
    /// - PRODUCT = 2
    ///
    /// State
    /// - ACTIVE = 0
    /// - FROZEN = 2
    ///
    /// Belongs To
    /// - CLINIC = 0
    /// - SALON = 2
    /// </remarks>
	[Authorize(Roles = "super-admin,admin")]
	[HttpDelete("{id}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Delete(Guid id)
	{
	    await _itemsService.Delete(id);
	    return Ok();
	}
	#endregion
}
