using Stage.Core.Exceptions;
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
            default:
                throw new ErrResponseBadRequest("Unkown role");
        }
    }
}