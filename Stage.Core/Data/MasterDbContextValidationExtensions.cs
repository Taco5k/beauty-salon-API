using Microsoft.EntityFrameworkCore;
using Stage.Core.Exceptions;
using Stage.Core.Models.Entities;

namespace Stage.Core.Data;

public static class MasterDbContextValidationExtensions
{
    public static async Task EnsureEntityExists<T>(this MasterDbContext context,
        Guid id,
        string errMsgKey = null)
    where T : BaseEntity
    {
        var entityExists = await context.Set<T>().AnyAsync(e => e.Id == id && !e.IsDeleted);
        if (!entityExists)
            throw new ErrResponseExceptionNotFound(errMsgKey);
    }

    #region Common
    public static async Task EnsureEntitiesIdsExists<T>(this MasterDbContext context,
        List<Guid>? ids = null,
        string errMsgKey = null)
        where T : BaseEntity
    {
        foreach (var id in ids ?? Enumerable.Empty<Guid>())
        {
            var isValid = await context.Set<T>().AnyAsync(e => e.Id == id && !e.IsDeleted);
            if (!isValid)
                //throw new ErrResponseExceptionNotFound($"Element with Id {id}. {errMsgEn}", $"العنصر ذو المعرف {id}");
                throw new ErrResponseExceptionNotFound();
        }
    }
    #endregion
    #region User
    public static async Task EnsureUserEmailIsUnique(this MasterDbContext context,
        string email,
        string errMsgKey = null)
    {
        var emailIsTaken = await context.Set<User>().AnyAsync(e => e.Email == email);
        if (emailIsTaken)
            throw new ErrResponseBadRequest(errMsgKey);
    }
    #endregion
}