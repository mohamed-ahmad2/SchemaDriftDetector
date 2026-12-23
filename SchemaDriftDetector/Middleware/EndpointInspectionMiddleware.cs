using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Template;
using Microsoft.Extensions.Caching.Memory;
using SchemaDriftDetector.Detection;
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
            if (currentEndpoint is RouteEndpoint routeEndpoint)
            {
                var routeTemplate = routeEndpoint.RoutePattern.RawText ?? "Not Exist";
                var httpMethod = httpContext.Request.Method;
                var environment = _webHost.EnvironmentName;
                var roles = httpContext.User.FindAll(ClaimTypes.Role)
                            .Select(c => c.Value)
                            .Distinct()
                            .OrderBy(role => role, StringComparer.Ordinal)
                            .ToArray();
                // var version = metadata. (how get)
                endpointKey = routeTemplate + "|" + httpMethod + "|" + environment + "|" + String.Join("|", roles);
            }
            else
            {
                await _next(httpContext);
                return;
            }

            var schemaChange = currentEndpoint.Metadata
                    .GetMetadata<SchemaChangeAttribute>();

            var intentionalChangeReason = schemaChange?.Reason;

            var response = httpContext.Response;

            // cache (soon)
            //if (!_memoryCache.TryGetValue(endpointKey, out Stream cacheValue))
            //{
            //    cacheValue = response.Body;
            //    var options = new MemoryCacheEntryOptions()
            //            .SetSlidingExpiration(TimeSpan.FromMinutes(30))
            //            .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

            //    _memoryCache.Set(endpointKey, cacheValue, options);
            //}
            //else
            //{
            //    await _next(httpContext);
            //    return;
            //}

            var originalBody = response.Body;

            // Capture body
            using MemoryStream memoryStream = new MemoryStream();

            try
            {
                response.Body = memoryStream;

                await _next(httpContext);

                // filter
                var isSuccessful =
                        response.StatusCode >= 200 &&
                        response.StatusCode < 300 &&
                        response.StatusCode != StatusCodes.Status204NoContent;

                var isJson = response.ContentType?.Contains(
                    "application/json",
                    StringComparison.OrdinalIgnoreCase) == true;



                if (isSuccessful && isJson)
                {
                    memoryStream.Seek(0, SeekOrigin.Begin);
                    // read json from stream

                    using var reader = new StreamReader(memoryStream, leaveOpen: true);
                    string jsonString = await reader.ReadToEndAsync() ?? string.Empty;

                    var capturedAt = DateTimeOffset.UtcNow;

                    SchemaJob job = new SchemaJob(endpointKey, jsonString, capturedAt, intentionalChangeReason);

                    // try write in channel
                    // static ?!
                    await new JobQueue().EnqueueJob(job);
                }
                memoryStream.Seek(0, SeekOrigin.Begin);
                await memoryStream.CopyToAsync(originalBody);
            }
            finally
            {
                response.Body = originalBody;
            }
        }
    }
}
