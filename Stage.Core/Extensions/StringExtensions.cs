using System.Text.RegularExpressions;

namespace Stage.Core.Extensions;

public static class StringExtensions
{
    public static string ToLocalizedUsername(this string input) =>
        input.Replace(" ", string.Empty);
    
    public static string RemoveSpaces(this string input) =>
        input.Replace(" ", string.Empty);
}