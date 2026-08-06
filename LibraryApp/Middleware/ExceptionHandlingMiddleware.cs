using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using System.Net;

namespace LibraryApp.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly ICompositeViewEngine _viewEngine;
        private readonly ITempDataProvider _tempDataProvider;
        private readonly LinkGenerator _linkGenerator;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger,
            ICompositeViewEngine viewEngine,
            ITempDataProvider tempDataProvider,
            LinkGenerator linkGenerator)
        {
            _next = next;
            _logger = logger;
            _viewEngine = viewEngine;
            _tempDataProvider = tempDataProvider;
            _linkGenerator = linkGenerator;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);

                if (context.Response.StatusCode >= 400 && !context.Response.HasStarted)
                {
                    await RenderStatusCodeViewAsync(context, context.Response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred.");

                string layout = GetLayoutForRequest(context);

                await RenderErrorViewAsync(context, ex, layout);
            }
        }

        private string _GetLayoutForRequest(HttpContext context)
        {
            string homePath = _linkGenerator.GetPathByAction("Index", "Home") ?? "/";
            string currentPath = context.Request.Path.Value?.TrimEnd('/').ToLowerInvariant() ?? "/";
            homePath = homePath.TrimEnd('/').ToLowerInvariant();

            return currentPath == homePath ? "_HomeLayout" : "_Layout";
        }

        private string GetLayoutForRequest(HttpContext context)
        {
            string homePath = _linkGenerator.GetPathByAction("Index", "Home") ?? "/";
            string currentPath = context.Request.Path.Value?.TrimEnd('/').ToLowerInvariant() ?? "/";
            homePath = homePath.TrimEnd('/').ToLowerInvariant();

            // If it's home or a top-level public route (like /ssas), use home layout
            if (currentPath == homePath || (!currentPath.Contains("/") || currentPath.Count(c => c == '/') == 1))
                return "_HomeLayout";

            // Otherwise, admin/internal pages use main layout
            return "_Layout";
        }

        private async Task RenderErrorViewAsync(HttpContext context, Exception ex, string layout)
        {
            context.Response.Clear();
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "text/html";

            var viewName = "~/Views/Shared/Error.cshtml";
            var viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
            {
                ["Message"] = "An unexpected error occurred.",
                ["Detail"] = ex.Message,
                ["Path"] = context.Request.Path,
                ["Layout"] = layout
            };

            await RenderViewAsync(context, viewName, viewData);
        }

        private async Task RenderStatusCodeViewAsync(HttpContext context, int statusCode)
        {
            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "text/html";

            string layout = GetLayoutForRequest(context);

            var viewName = "~/Views/Shared/StatusCode.cshtml";
            var viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
            {
                ["StatusCode"] = statusCode,
                ["Message"] = statusCode switch
                {
                    404 => "Sorry, the page you requested could not be found.",
                    403 => "You are not authorized to access this resource.",
                    500 => "An unexpected server error occurred.",
                    _ => "An unexpected error occurred."
                },
                ["Layout"] = layout
            };

            await RenderViewAsync(context, viewName, viewData);
        }

        private async Task RenderViewAsync(HttpContext context, string viewName, ViewDataDictionary viewData)
        {
            var routeData = context.GetRouteData() ?? new RouteData();
            var actionContext = new ActionContext(context, routeData, new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor());
            var viewResult = _viewEngine.GetView(null, viewName, true);

            if (!viewResult.Success)
            {
                await context.Response.WriteAsync($"<h3>Error view '{viewName}' not found.</h3>");
                return;
            }

            using var writer = new StringWriter();
            var tempData = new TempDataDictionary(context, _tempDataProvider);
            var viewContext = new ViewContext(actionContext, viewResult.View, viewData, tempData, writer, new HtmlHelperOptions());

            await viewResult.View.RenderAsync(viewContext);
            await context.Response.WriteAsync(writer.ToString());
        }
    }

    public static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
}
