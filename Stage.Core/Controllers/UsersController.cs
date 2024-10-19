using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stage.Core.Models.Entities;
using Stage.Core.ActionFilters;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Services;

namespace Stage.Core.Controllers;

/// <summary>
/// Basic cruds
/// </summary>
public class UsersController : BaseController
{
    private readonly IUsersService _usersService;

    public UsersController(IUsersService usersService)
    {
        _usersService = usersService;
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
    /// Static Role:
    /// - SUPER_ADMIN = 0
    /// - ADMIN = 10
    /// - REC = 12
    /// - DEP = 14
    /// - CASHIER = 16
    /// - DUMMY = 69
    /// 
    /// User Creation Type:
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// </remarks>
    [TypeFilter(typeof(SoftDeleteAccessFilterActionFilter))]
    [Authorize]
    [HttpGet]
    public async Task<ActionResult<Response<PagedList<UserDTO>>>> GetAll([FromQuery] UserFilterDTO filter) =>
        Ok(await _usersService.GetAll(filter));

    /// <summary>
    /// Retrieves a single instance by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    ///
    /// Enums
    /// ---
    /// Static Role:
    /// - SUPER_ADMIN = 0
    /// - ADMIN = 10
    /// - REC = 12
    /// - DEP = 14
    /// - CASHIER = 16
    /// - DUMMY = 69
    /// 
    /// User Creation Type:
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// </remarks>
    [Authorize]
    [HttpGet("{id}")]
    public async Task<ActionResult<Response<UserDTO>>> GetById(Guid id) =>
        Ok(await _usersService.GetById(id));

    /// <summary>
    /// Creates a new instance
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    ///
    /// Enums
    /// ---
    /// Static Role:
    /// - SUPER_ADMIN = 0
    /// - ADMIN = 10
    /// - REC = 12
    /// - DEP = 14
    /// - CASHIER = 16
    /// - DUMMY = 69
    /// 
    /// User Creation Type:
    /// - SEEDED = 0.
    /// - NORMAL_CRUD = 2.
    /// </remarks>
    [Authorize(Roles = "super-admin,admin")]
    [HttpPost]
    public async Task<ActionResult<Response<UserDTO>>> Create([Required][FromBody] UserFormDTO form)
    {
        form.CreationType = UserCreationType.NORMAL_CRUD;
        return Ok(await _usersService.Create(form));
    }

    /// <summary>
    /// Updates an instance determined by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    /// 
    /// Enums
    /// ---
    /// Static Role:
    /// - SUPER_ADMIN = 0
    /// - ADMIN = 10
    /// - REC = 12
    /// - DEP = 14
    /// - CASHIER = 16
    /// - DUMMY = 69
    /// 
    /// User Creation Type:
    /// - SEEDED = 0.
    /// - NORMAL_CRUD = 2.
    /// </remarks>
    [Authorize(Roles = "super-admin,admin")]
    [HttpPut("{id}")]
    public async Task<ActionResult<Response<UserDTO>>> Update(Guid id, [Required] [FromBody] UserUpdateDTO update)
    {
        await _usersService.Update(update);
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
    /// Static Role:
    /// - SUPER_ADMIN = 0
    /// - ADMIN = 10
    /// - REC = 12
    /// - DEP = 14
    /// - CASHIER = 16
    /// - DUMMY = 69
    /// 
    /// User Creation Type:
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// </remarks>
    [Authorize(Roles = "super-admin,admin")]
    [HttpDelete("{id}")]
    [ProducesResponseType(200)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _usersService.Delete(id);
        return Ok();
    }
    #endregion

    #region Current user
    /// <summary>
    /// Retrieves your current user
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    ///
    /// Enums
    /// ---
    /// Static Role:
    /// - SUPER_ADMIN = 0
    /// - ADMIN = 10
    /// - REC = 12
    /// - DEP = 14
    /// - CASHIER = 16
    /// - DUMMY = 69
    /// 
    /// User Creation Type:
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// </remarks>
    [Authorize]
    [HttpGet("current")]
    public async Task<ActionResult<Response<UserDTO>>> GetCurrent() =>
        Ok(await _usersService.GetById(CurId));

    /// <summary>
    /// Updates your current user
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    ///
    /// Notes:
    /// - `email` if enforced to be null.
    /// - `phone` if enforced to be null.
    ///
    /// Enums
    /// ---
    /// Static Role:
    /// - SUPER_ADMIN = 0
    /// - ADMIN = 10
    /// - REC = 12
    /// - DEP = 14
    /// - CASHIER = 16
    /// - DUMMY = 69
    /// 
    /// User Creation Type:
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// </remarks>
    [HttpPut("current")]
    public async Task<ActionResult<Response<UserDTO>>> UpdateCurrent([FromBody] UserUpdateDTO update)
    {
        update.Email = null;
        update.Phone = null;

        update.Id = CurId;
        
        await _usersService.Update(update);
        return Ok();
    }
    #endregion
}