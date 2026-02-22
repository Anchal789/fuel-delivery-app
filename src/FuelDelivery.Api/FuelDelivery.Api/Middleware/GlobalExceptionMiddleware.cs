using FuelDelivery.Application.Common;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;

namespace FuelDelivery.Api.Middleware
{
    /// <summary>
    /// Catches ALL unhandled exceptions.
    /// Maps custom exceptions → HTTP status codes.
    /// Returns standardized ResponseModel — controllers stay clean.
    /// Logs via Serilog (ILogger is Serilog under the hood after DI setup).
    /// </summary>
    public sealed class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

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

        private async Task HandleAsync(HttpContext ctx, Exception ex)
        {
            var traceId = ctx.TraceIdentifier;

            var (status, message, errors) = ex switch
            {
                ValidationExceptions ve => (HttpStatusCode.UnprocessableEntity, ve.Message, ve.Errors.ToList()),
                UnauthorizedException ue => (HttpStatusCode.Unauthorized, ue.Message, (List<string>)[]),
                ForbiddenException fe => (HttpStatusCode.Forbidden, fe.Message, (List<string>)[]),
                NotFoundException nfe => (HttpStatusCode.NotFound, nfe.Message, (List<string>)[]),
                ConflictException ce => (HttpStatusCode.Conflict, ce.Message, (List<string>)[]),
                AppException ae => (HttpStatusCode.BadRequest, ae.Message, (List<string>)[]),
                _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.", (List<string>)[])
            };

            if (status == HttpStatusCode.InternalServerError)
                _logger.LogError(ex, "Unhandled exception [TraceId: {TraceId}]", traceId);
            else
                _logger.LogWarning("Handled exception [{Status}]: {Message} [TraceId: {TraceId}]", status, message, traceId);

            ctx.Response.StatusCode = (int)status;
            ctx.Response.ContentType = "application/json";

            var body = ResponseModel.Fail(message, errors, traceId);
            await ctx.Response.WriteAsync(JsonSerializer.Serialize(body, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }));
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var traceId = context.TraceIdentifier;
            var statusCode = HttpStatusCode.InternalServerError;
            var message = "An unexpected error occurred.";
            var errors = new List<string>();

            switch (exception)
            {
                case ValidationExceptions vex:
                    statusCode = HttpStatusCode.BadRequest;
                    message = vex.Message;
                    errors = vex.Errors.ToList();
                    _logger.LogWarning(vex, "Validation error | TraceId: {TraceId}", traceId);
                    break;

                case ConflictException cex:
                    statusCode = HttpStatusCode.Conflict;
                    message = cex.Message;
                    _logger.LogWarning(cex, "Conflict error | TraceId: {TraceId}", traceId);
                    break;

                case NotFoundException nex:
                    statusCode = HttpStatusCode.NotFound;
                    message = nex.Message;
                    _logger.LogWarning(nex, "Not found | TraceId: {TraceId}", traceId);
                    break;

                case UnauthorizedException uex:
                    statusCode = HttpStatusCode.Unauthorized;
                    message = uex.Message;
                    _logger.LogWarning(uex, "Unauthorized | TraceId: {TraceId}", traceId);
                    break;

                case ForbiddenException fex:
                    statusCode = HttpStatusCode.Forbidden;
                    message = fex.Message;
                    _logger.LogWarning(fex, "Forbidden | TraceId: {TraceId}", traceId);
                    break;

                case AppException aex:
                    statusCode = HttpStatusCode.BadRequest;
                    message = aex.Message;
                    _logger.LogWarning(aex, "App error | TraceId: {TraceId}", traceId);
                    break;

                default:
                    // Unexpected — log full details, return generic message (don't leak internals)
                    _logger.LogError(exception, "Unhandled exception | TraceId: {TraceId}", traceId);
                    break;
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var response = ResponseModel.Fail(message, errors, traceId);
            var json = JsonSerializer.Serialize(response, _jsonOptions);

            await context.Response.WriteAsync(json);
        }
    }
}
