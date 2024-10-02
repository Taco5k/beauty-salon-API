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
            case StaticRole.DUMMY:
                return "dummy";
            
            case StaticRole.RECEPTIONIST:
                return "receptionist";
            default:
                ErrResponseThrower.BadRequest("");
                throw new NotImplementedException();
        }
    }
}