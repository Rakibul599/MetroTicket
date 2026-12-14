using System.Net;
using System.Text.Json;
using log4net;

namespace MetroTicket.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private static readonly ILog _logger = LogManager.GetLogger(typeof(GlobalExceptionMiddleware));
        private readonly RequestDelegate _next;

        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                //Console.WriteLine($"Method: {context.Request.Method}, Path: {context.Request.Path}, Query: {context.Request.QueryString}");
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var (statusCode, message) = exception switch
            {
                ArgumentException argEx => ((int)HttpStatusCode.BadRequest, argEx.Message),
                KeyNotFoundException notFoundEx => ((int)HttpStatusCode.NotFound, notFoundEx.Message),
                InvalidOperationException invalidOpEx => ((int)HttpStatusCode.Conflict, invalidOpEx.Message),
                _ => ((int)HttpStatusCode.InternalServerError, "An unexpected error occurred. Please try again later.")
            };

            if (statusCode >= 500)
            {
                _logger.Error($"Unhandled exception on {context.Request.Method} {context.Request.Path}", exception);
            }
            else
            {
                _logger.Warn($"Request error ({statusCode}) on {context.Request.Method} {context.Request.Path}: {exception.Message}");
            }

            if (context.Response.HasStarted)
            {
                return;
            }

            if (IsApiRequest(context.Request))
            {
                context.Response.Clear();
                context.Response.StatusCode = statusCode;
                context.Response.ContentType = "application/json";

                var payload = JsonSerializer.Serialize(new
                {
                    statusCode,
                    message,
                    traceId = context.TraceIdentifier
                });

                await context.Response.WriteAsync(payload);
                return;
            }

            context.Response.Clear();
            context.Response.Redirect("/Error");
        }

        private static bool IsApiRequest(HttpRequest request)
        {
            if (request.Path.StartsWithSegments("/BookTickets"))
            {
                return true;
            }

            var accept = request.Headers.Accept.ToString();
            var contentType = request.ContentType ?? string.Empty;
            return accept.Contains("application/json", StringComparison.OrdinalIgnoreCase) ||
                   contentType.Contains("application/json", StringComparison.OrdinalIgnoreCase);
        }
    }
}
