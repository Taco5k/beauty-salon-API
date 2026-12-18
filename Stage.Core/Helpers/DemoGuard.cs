using Stage.Core.Models.Entities;

namespace Stage.Core.Helpers;

/// <summary>
/// On the public demo (Seed:Demo=true) the shared demo logins must keep working,
/// so nobody can change their password, edit or delete them.
/// </summary>
public static class DemoGuard
{
    public static bool IsDemoMode => ConfigProvider.config.GetValue<bool>("Seed:Demo");

    public static bool IsDemoAccount(User? user) =>
        IsDemoMode && user is { CreationType: UserCreationType.SEEDED };
}
