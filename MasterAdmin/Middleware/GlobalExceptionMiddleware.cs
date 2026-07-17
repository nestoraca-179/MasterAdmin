using FluentValidation;
using MasterAdmin.Domain.Exceptions;
using System.Text.Json;

namespace MasterAdmin.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            _logger.LogError(exception, "Error not handled by API");

            var statusCode = StatusCodes.Status500InternalServerError;
            var response = new
            {
                StatusCode = StatusCodes.Status500InternalServerError,
                Message = "An internal server error occurred.",
                Detail = exception.Message // In development, you can show more details
            };

            if (exception is DomainException || exception is ValidationException)
            {
                statusCode = StatusCodes.Status400BadRequest;
                response = new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "A validation or domain error occurred.", // exception.Message,
                    Detail = exception.Message
                };
            }
            else if (exception is InvalidOperationException invalidOpEx)
            {
                statusCode = StatusCodes.Status409Conflict;
                response = new
                {
                    StatusCode = StatusCodes.Status409Conflict,
                    Message = "A conflict error occurred.",
                    Detail = invalidOpEx.Message
                };
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}