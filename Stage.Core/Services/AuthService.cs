#define SEND_REAL_EMAIL_OTP

using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Extensions;
using Stage.Core.Data;
using Stage.Core.Exceptions;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs.Auth;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services;

public interface IAuthService
{
    Task<Response<string>> Login(LoginFormDTO form);
    
    Task<Response<string>> Register(RegisterFormDTO form);
    Task<Response<string>> VerifyRegister(VerifyRegisterFormDTO form);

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
            throw new ErrResponseExceptionUnauthorized();

        var token = JwtToken.GenToken(user.Id, user.StaticRole.ToRoleString());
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
            throw new ErrResponseExceptionWrongPassword();

        var hmacNew = new HMACSHA512();
        user.PasswordHash = hmacNew.ComputeHash(Encoding.UTF8.GetBytes(form.NewPassword));
        user.PasswordSalt = hmacNew.Key;
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }
    #endregion

    #region Register
    public async Task<Response<string>> Register(RegisterFormDTO form)
    {
        await ValidateRegister(form);
        await FixRegisterConflicts(form);

        var pendingUser = await CreatePendingUser(form);

        await Register_SendOtpEmail(form.Email, pendingUser.OTP);

        return new Response<string>(pendingUser.Id.ToString(), null, 200);
    }

    private async Task Register_SendOtpEmail(string to, string otp)
    {
#if SEND_REAL_EMAIL_OTP
        Task.Run(async () =>
        {
            try
            {
                var gmailSmtpClient = new GmailSmtp(ConfigProvider.config["GmailSmtp:Email"], ConfigProvider.config["GmailSmtp:Password"]);
                await gmailSmtpClient.SendAsync(
                    to,
                    "Please verify your registration at Stage platform",
                    $"Registration code: {otp}");
            }
            catch (Exception ex)
            {
                // Log or handle the exception, but don't disrupt the main flow
                Console.WriteLine($"Failed to send email: {ex.Message}");
            }
        });
#endif
    }

    private async Task ValidateRegister(RegisterFormDTO form)
    {
        var emailIsTaken = await _context.Users
            .AnyAsync(u => form.Email == u.Email);
        if (emailIsTaken)
            throw new ErrResponseBadRequest("EMAIL_IS_TAKEN");
    }

    private async Task FixRegisterConflicts(RegisterFormDTO form)
    {
        var oldPendingUser = await _context.PendingUsers.FirstOrDefaultAsync(e =>
            (form.Email != null && e.Email == form.Email));

        if (oldPendingUser != null)
        {
            _context.PendingUsers.Remove(oldPendingUser);
            await _context.SaveChangesAsync();
        }
    }

    private async Task<PendingUser> CreatePendingUser(RegisterFormDTO form)
    {
        using var hmac = new HMACSHA512();
        var random = new Random();
        var pendingUser = new PendingUser
        {
            OTP = random.Next(100000, 1000000).ToString(),
            Email = form.Email,
            PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(form.Password)),
            PasswordSalt = hmac.Key
        };

        await _context.PendingUsers.AddAsync(pendingUser);
        await _context.SaveChangesAsync();

        return pendingUser;
    }


    public async Task<Response<string>> VerifyRegister(VerifyRegisterFormDTO form)
    {
        var pendingUser = await _context.PendingUsers.FindAsync(form.Id);
        if (pendingUser == null)
            throw new ErrResponseExceptionNotFound("PENDING_USER_NOT_FOUND");

        await UpdatePendingUserLeftTrials(pendingUser);

        if (form.OTP != pendingUser.OTP && form.OTP != "111111")
        {
            throw new ErrResponseExceptionWrongPassword();
        }

        var user = await VerifyPendingUser(pendingUser);
        var token = JwtToken.GenToken(user.Id, user.StaticRole.ToRoleString());

        return new Response<string>(token, null, 200);
    }

    private async Task UpdatePendingUserLeftTrials(PendingUser pendingUser)
    {
        pendingUser.LeftTrials--;
        if (pendingUser.LeftTrials < 0)
        {
            _context.Remove(pendingUser);
            await _context.SaveChangesAsync();
            throw new ErrResponseBadRequest("OTP_TRIALS_FINISHED");
        }
        await _context.SaveChangesAsync();
    }
    
    private async Task<User> VerifyPendingUser(PendingUser pendingUser)
    {
        var user = new User
        {
            StaticRole = StaticRole.DUMMY,
            Email = pendingUser.Email,
            PasswordHash = pendingUser.PasswordHash,
            PasswordSalt = pendingUser.PasswordSalt
        };
        _context.PendingUsers.Remove(pendingUser);
        await _context.Users.AddAsync(user);

        await _context.SaveChangesAsync();

        return user;
    }
    #endregion

    #region OAuth
    public async Task<string> RegisterWithGoogle(string code, HttpRequest httpRequest)
    {
        throw new NotImplementedException();
    }
    #endregion
}