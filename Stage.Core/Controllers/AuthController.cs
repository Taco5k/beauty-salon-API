using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stage.Core.Controllers;
using Stage.Core.Extensions;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs.Auth;
using Stage.Core.Services;

namespace Stage.Core.Controllers;

/// <summary>
/// Login and password operations
/// </summary>
public class AuthController : BaseController
{
    private readonly IAuthService _authService;
    private readonly PhoneNumberNormalizer _phoneNumberNormalizer; 
    public AuthController(IAuthService authService, PhoneNumberNormalizer phoneNumberNormalizer)
    {
        _authService = authService;
        _phoneNumberNormalizer = phoneNumberNormalizer;
    }


    #region Login
    /// <summary>
    /// Handles user login
    /// </summary>
    /// <remarks>
    /// Required Roles: `None`
    /// 
    /// Default accounts (All have "string" as password):
    /// - sa@example.com (Super Admin)
    /// - a@example.com (Admin)
    ///
    /// Static Roles:
    /// - SUPER_ADMIN = 0 (Can do almost anything)
    /// - ADMIN = 10 (Dynamic roles apply to it)
    /// - DUMMY = 69 (Dummy)
    /// 
    /// Notes: We aren't sure what's the login method for now so expect to change it to usersnames or whatever later.
    /// </remarks>
    [HttpPost("login")]
    public async Task<ActionResult<Response<string>>> Login([Required][FromBody] LoginFormDTO form)
    {
        form.Email = form.Email.RemoveSpaces();
        return Ok(await _authService.Login(form));
    }
    #endregion

    #region Password Ops
    /// <summary>
    /// Reset your password
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    /// </remarks>
    [Authorize(Roles = "super-admin,personal")]
    [HttpPost("reset-password")]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> ResetPassword([Required][FromBody] ResetPasswordFormDTO form)
    {
        await _authService.ResetPassword(CurId, form);
        return Ok(new Response<object>(null, null, 200));
    }
    #endregion
}