using Stage.Core.Helpers;
using Stage.Core.Models.Entities;

namespace Stage.Core.Extensions;

public static class RoleTypeExtensions
{
    public static string ToRoleString(this StaticRole staticRole)
    {
        switch (staticRole)
        {
            case StaticRole.SUPER_ADMIN:
                return "super-admin";
            case StaticRole.ADMIN:
                return "admin";
            case StaticRole.REC:
                return "rec";
            case StaticRole.CASHIER:
                return "cashier";
            case StaticRole.DEP:
                return "dep";
            case StaticRole.DUMMY:
                return "dummy";
            default:
                ErrResponseThrower.BadRequest("");
                throw new NotImplementedException();
        }
    }
}