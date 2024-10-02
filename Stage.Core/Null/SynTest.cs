using System.Diagnostics.CodeAnalysis;

namespace Stage.Core.Null;

public class SynTest
{
    public static void AcceptOnlyDate([StringSyntax("Date")] string date)
    {
        
    }
}