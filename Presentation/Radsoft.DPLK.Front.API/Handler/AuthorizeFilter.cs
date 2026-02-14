using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;
using System.Security.Claims;

namespace Radsoft.DPLK.Front.API.Handler;

public class AuthorizeFilter : IAuthorizationFilter
{
    private readonly ApplicationConfig _ApplicationConfig;
    public AuthorizeFilter(IOptions<ApplicationConfig> applicationConfigOptions)
    {
        _ApplicationConfig = applicationConfigOptions.Value;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (SkipAuthorization(context))
            return;

        var response = new ObjectResponse<object>();
        response.UnAuthorized("Authorization has been denied for this request.");

        try
        {
            var identity = context.HttpContext.User.Identity as ClaimsIdentity;
            if (identity != null && identity.Claims != null && identity.Claims.Any())
            {
                //if (identity.Claims.Count(c => c.Type == ClaimTypes.Role) == 0)
                //{ 
                //    context.HttpContext.Response.StatusCode = 401;
                //    context.Result = new JsonResult(response);
                //}
            }
            else if (context.HttpContext.Request.Headers.TryGetValue(_ApplicationConfig.Integration.Core.ApiTokenKeyName, out var value))
            {
                if (_ApplicationConfig.Integration.Core.ApiTokenKeyValue != value)
                {
                    context.HttpContext.Response.StatusCode = 401;
                    response.UnAuthorized("Token key not match!");
                    context.Result = new JsonResult(response);
                    return;
                }
            }
            else
            {
                context.HttpContext.Response.StatusCode = 401;
                context.Result = new JsonResult(response);
            }
            return;
        }
        catch (Exception ex)
        {
            context.HttpContext.Response.StatusCode = 401;
            response.UnAuthorized(ex.Message);
            context.Result = new JsonResult(response);
            return;
        }
    }

    private bool SkipAuthorization(AuthorizationFilterContext context)
    {
        var attributes = context.ActionDescriptor.EndpointMetadata.OfType<AllowAnonymousAttribute>();

        if (attributes != null && attributes.Any())
            return true;
        return false;
    }
}
