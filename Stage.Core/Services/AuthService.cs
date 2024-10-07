#define SEND_REAL_EMAIL_OTP

using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Extensions;
using Stage.Core.Data;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs.Auth;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services;

public interface IAuthService
{
    Task<Response<string>> Login(LoginFormDTO form);

    Task<string> RegisterWithGoogle(string code, HttpRequest httpRequest);

    
    Task ResetPassword(Guid userId, ResetPasswordFormDTO form);
}

public class AuthService : BaseService, IAuthService
{
    public AuthService(MasterDbContext context, IMapper mapper) : base(context, mapper)
    {
    }

    #region Auth
    public async Task<Response<string>> Login(LoginFormDTO form)
    {
        var user = await _context.GetOrException<User>(e => e.Email == form.Email);

        using var hmac = new HMACSHA512(user.PasswordSalt);
        var dtoHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(form.Password));
        if (!user.PasswordHash.SequenceEqual(dtoHash))
            ErrResponseThrower.Unauthorized();

        var token = JwtToken.GenToken(user.Id, user.Role.ToRoleString());
        _context.Update(user);
        await _context.SaveChangesAsync();
            
        return new Response<string>(token, null, 200);
    }
    
    public async Task ResetPassword(Guid userId, ResetPasswordFormDTO form)
    {
        var user = await _context.Users.FindAsync(userId);

        var hmacOld = new HMACSHA512(user.PasswordSalt);
        var dtoOldPassHash = hmacOld.ComputeHash(Encoding.UTF8.GetBytes(form.OldPassword));
        if (!user.PasswordHash.SequenceEqual(dtoOldPassHash))
            ErrResponseThrower.Unauthorized();

        var hmacNew = new HMACSHA512();
        user.PasswordHash = hmacNew.ComputeHash(Encoding.UTF8.GetBytes(form.NewPassword));
        user.PasswordSalt = hmacNew.Key;
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }
    #endregion

    #region OAuth
    public async Task<string> RegisterWithGoogle(string code, HttpRequest httpRequest)
    {
        throw new NotImplementedException();
    }
    #endregion
}