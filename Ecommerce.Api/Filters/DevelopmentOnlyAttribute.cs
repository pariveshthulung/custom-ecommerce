using Microsoft.AspNetCore.Mvc.Filters;

namespace Ecommerce.Api.Filters;

/// <summary>
/// Makes an endpoint return 404 outside the Development environment,
/// e.g. the seeder endpoints that create a default super-admin.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class DevelopmentOnlyAttribute : Attribute, IResourceFilter
{
    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        var environment = context.HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();
        if (!environment.IsDevelopment())
        {
            context.Result = new NotFoundResult();
        }
    }

    public void OnResourceExecuted(ResourceExecutedContext context) { }
}
