using Microsoft.AspNetCore.Diagnostics;
using MSI.Application.Common;
using System.Net;
using System.Text.Json;


namespace MSI.WebAPI.Middleware
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly IHostEnvironment _env;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "An unhandled exception occurred: {Message}", exception.Message);

            httpContext.Response.ContentType = "application/json";

            var statusCode = (int)HttpStatusCode.InternalServerError;
            var message = "متأسفانه خطایی در سمت سرور رخ داده است.";

            if (exception is UnauthorizedAccessException)
            {
                statusCode = (int)HttpStatusCode.Unauthorized;
                message = "شما دسترسی لازم برای این عملیات را ندارید.";
            }

            httpContext.Response.StatusCode = statusCode;

            var errorDetails = _env.IsDevelopment()
                ? new List<string> { exception.Message, exception.StackTrace }
                : new List<string> { "Internal Server Error" };

            var response = ApiResponse<object>.Failure(statusCode, message, errorDetails);

            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            await httpContext.Response.WriteAsJsonAsync(response, jsonOptions, cancellationToken);

            return true; 
        }
    }

}
