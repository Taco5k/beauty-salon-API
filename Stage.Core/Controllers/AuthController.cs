using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stage.Core.Controllers;
using Stage.Core.Extensions;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs.Auth;
using Stage.Core.Services;

namespace Stage.Core.Controllers;

/// <summary>
/// Auth, OAuth, Otp orders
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
    ///
    /// Static Roles:
    /// - SUPER_ADMIN = 0 (Can do almost anything)
    /// - ADMIN = 10 (Dynamic roles apply to it)
    /// - DUMMY = 69 (Dummy)
    /// - RECEPTIONIST = 100
    /// 
    /// Notes: We aren't sure what's the login method for now so expect to change it to usersnames or whatever later.
    /// </remarks>
    [HttpPost("login")]
    public async Task<ActionResult<Response<string>>> Login([FromBody] LoginFormDTO form)
    {
        form.Email = form.Email.RemoveSpaces();
        return Ok(await _authService.Login(form));
    }
    #endregion

    #region Register
    /// <summary>
    /// Register request then go validate your otp
    /// </summary>
    /// <remarks>
    /// Required Roles: `None`
    /// 
    /// Static Roles:
    /// - SUPER_ADMIN = 0 (Can do almost anything)
    /// - ADMIN = 10 (Dynamic roles apply to it)
    /// - DUMMY = 69 (Dummy)
    /// - RECEPTIONIST = 100
    /// 
    /// Notes:
    /// - You'll retrieve an `Id` to use later at `verify-register` endpoint.
    /// - We aren't sure what's the login method for now so expect to change it to usersnames or whatever later.
    /// - An otp will be sent to your email inbox.
    /// </remarks>
    [HttpPost("register")]
    public async Task<ActionResult<Response<string>>> Register([FromBody] RegisterFormDTO form)
    {
        form.Email = form.Email.RemoveSpaces();
        return Ok(await _authService.Register(form));
    }
    
    /// <summary>
    /// Verify your registration using an otp
    /// </summary>
    /// <remarks>
    /// Required Roles: `None`
    ///
    /// Notes:
    /// - You should get the otp at your email inbox.
    /// - Max trials = `6`.
    /// - Default Otp = 111111.
    /// </remarks>
    [HttpPost("verify-register")]
    public async Task<ActionResult<Response<string>>> VerifyRegister([FromBody] VerifyRegisterFormDTO form) =>
        Ok(await _authService.VerifyRegister(form));
    #endregion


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
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordFormDTO form)
    {
        await _authService.ResetPassword(CurId, form);
        return Ok(new Response<object>(null, null, 200));
    }
}
