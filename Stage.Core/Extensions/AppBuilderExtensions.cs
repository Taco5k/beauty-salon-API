using System.Net;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Helpers;
using Stage.Core.Data;
using Stage.Core.Exceptions;

namespace Stage.Core.Extensions;

public static class AppBuilderExtensions
{
    public static IApplicationBuilder UseErrResponseExceptionHandler(this IApplicationBuilder app)
    {
        app.UseExceptionHandler(errorApp =>
        {
            errorApp.Run(async context =>
            {
                var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
                var exception = exceptionHandlerPathFeature.Error;

                if (exception is ErrResponseException responseException)
                {
                    context.Response.StatusCode = responseException.StatusCode;
                    context.Response.ContentType = "application/json";
                    var responseJson = responseException.ToJson(context);
                    await context.Response.WriteAsync(responseJson);
                }
            });
        });

        return app;
    } 

    public static IApplicationBuilder UseAuth(this IApplicationBuilder app)
    {
        app.UseAuthentication();
        app.UseAuthorization();
    
        app.Use(async (context, next) =>
        {
            var endpoint = context.GetEndpoint();
            if (endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() != null)
            {
                await next.Invoke();
                return;
            }

            if (context.User.Identity.IsAuthenticated)
            {
                var dbContext = context.RequestServices.GetRequiredService<MasterDbContext>();

                var userId = Guid.Parse(context.User.FindFirstValue(ClaimTypes.NameIdentifier));
                var user = await dbContext.Users.Where(e => !e.IsDeleted).FirstOrDefaultAsync(e => e.Id == userId);

                if (user == null)
                    throw new ErrResponseExceptionUnauthorized();
            }

            await next.Invoke();
        });

        return app;

    }

    
    public static IApplicationBuilder UseCustomSwagger(this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(opt =>
        {
            opt.SwaggerEndpoint("/swagger/Main/swagger.json", "v1");
            opt.RoutePrefix = string.Empty;
            
            opt.InjectStylesheet("/swagger/swagger-dark.css");
            opt.InjectJavascript("/swagger/theme-switcher.js");
            
            opt.DocumentTitle = "Stage Swagger";
            opt.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
            opt.DisplayRequestDuration();
            
            opt.EnableFilter();
            opt.EnableValidator();
            opt.EnableDeepLinking();
            opt.EnablePersistAuthorization();
            opt.EnableTryItOutByDefault();
            
        });

        return app;
    }
}
