using Stage.Core.Models.Entities;

namespace Stage.Core.Extensions;

public static class GenderExtensions
{
    public static string ToGenderName(this Gender? gender)
    {
        return gender switch
        {
            Gender.MALE => "Male",
            Gender.FEMALE => "Female",
            _ => "Non-Conforming"
        };
    }
}