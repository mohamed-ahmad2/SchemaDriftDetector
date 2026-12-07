using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Template;
using Microsoft.Extensions.Caching.Memory;
using System.Net;
using System.Net.Http;
using System.Security.Claims;

namespace SchemaDriftDetector.Middleware
{
    public class EndpointInspectionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IWebHostEnvironment _webHost;
        private readonly IMemoryCache _memoryCache;
      

        public EndpointInspectionMiddleware(RequestDelegate next, IWebHostEnvironment webHost, IMemoryCache memoryCache)
        {
            _next = next;
            _webHost = webHost;
            _memoryCache = memoryCache;

        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            // get endpoint
            var currentEndpoint = httpContext.GetEndpoint();

            if (currentEndpoint == null)
            {
                await _next(httpContext);
                return;
            }

            var metadata = currentEndpoint?.Metadata;

            string endpointKey = string.Empty;
            if (currentEndpoint is RouteEndpoint routeEndpoint) {
                var routeTemplate = routeEndpoint.RoutePattern.RawText ?? "Not Exist";
                var httpMethod =  httpContext.Request.Method;
                var environment = _webHost.EnvironmentName;
                var roles = httpContext.User.FindAll(ClaimTypes.Role)
                            .Select(c => c.Value)
                            .Distinct()
                            .OrderBy(role => role, StringComparer.Ordinal)
                            .ToArray();
                // var version = metadata. (how get)
                endpointKey = routeTemplate + "|" + httpMethod + "|" + environment + "|"+ String.Join("|", roles);
            }
            else
            {
                await _next(httpContext);
                return;
            }

                // cache (soon)
                //if(!_memoryCache.TryGetValue(endpointKey, out string cacheValue)) {
                //    cacheValue = endpointKey;

                //    _memoryCache.Set(endpointKey, cacheValue);
                //}

                await _next(httpContext);

            // filter
            var response = httpContext.Response;

            var isSuccessful =
                response.StatusCode >= 200 &&
                response.StatusCode < 300 &&
                response.StatusCode != StatusCodes.Status204NoContent;

            var isJson = response.ContentType?.Contains(
                "application/json",
                StringComparison.OrdinalIgnoreCase) == true;

            if (isSuccessful && isJson)
            {
                // Capture body
            }
        }
    }
}
