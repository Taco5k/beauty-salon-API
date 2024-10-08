using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace Stage.Core.Helpers;

public class KebabCaseControllerModelConvention : IOutboundParameterTransformer
{
    public string TransformOutbound(object? value) => value != null 
        ? Regex.Replace(value.ToString(), "([a-z])([A-Z])", "$1-$2").ToLower() // to kebab 
        : null; 
}