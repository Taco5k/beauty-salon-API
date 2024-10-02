using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc.Routing;

namespace Stage.Core.Null;

[AttributeUsage(AttributeTargets.Method)]
public class FooAttribute : Attribute
{
    public FooAttribute(string x)
    {
        
    }
}

public class HttpKhalidAttribute : HttpMethodAttribute
{
#nullable disable
  private static readonly IEnumerable<string> _supportedMethods = ["KHALID"];

  /// <summary>
  /// Creates a new <see cref="T:Microsoft.AspNetCore.Mvc.HttpGetAttribute" />.
  /// </summary>
  public HttpKhalidAttribute()
    : base(HttpKhalidAttribute._supportedMethods)
  {
  }

#nullable enable
  /// <summary>
  /// Creates a new <see cref="T:Microsoft.AspNetCore.Mvc.HttpGetAttribute" /> with the given route template.
  /// </summary>
  /// <param name="template">The route template. May not be null.</param>
  public HttpKhalidAttribute([StringSyntax("Route")] string template)
    : base(HttpKhalidAttribute._supportedMethods, template)
  {
    ArgumentNullException.ThrowIfNull((object)template, nameof(template));
  }
}

public class HttpFalihAttribute : HttpMethodAttribute
{
  #nullable disable
  private static readonly IEnumerable<string> _supportedMethods = ["FALIH"];

  public HttpFalihAttribute() : base(_supportedMethods) {}
  
  #nullable enable
  public HttpFalihAttribute([StringSyntax("Route")] string template)
    : base (_supportedMethods, template)
  {
    ArgumentNullException.ThrowIfNull(template, nameof(template)); // The way this exception is interesting, I want to mess around and create some of my own as well
  }
}