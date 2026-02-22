using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuelDelivery.Application.Common
{
    public sealed class ResponseModel<T>
    {
        public bool Success { get; init; }
        public string Message { get; init; } = string.Empty;
        public T? Data { get; init; }
        public List<string> Errors { get; init; } = [];
        public string? TraceId { get; init; }

        public static ResponseModel<T> Ok(T data, string message = "Success", string? traceId = null) =>
            new() { Success = true, Message = message, Data = data, TraceId = traceId };

        public static ResponseModel<T> Fail(string message, List<string>? errors = null, string? traceId = null) =>
            new() { Success = false, Message = message, Errors = errors ?? [], TraceId = traceId };
    }

    public sealed class ResponseModel
    {
        public bool Success { get; init; }
        public string Message { get; init; } = string.Empty;
        public List<string> Errors { get; init; } = [];
        public string? TraceId { get; init; }

        public static ResponseModel Ok(string message = "Success", string? traceId = null) =>
            new() { Success = true, Message = message, TraceId = traceId };

        public static ResponseModel Fail(string message, List<string>? errors = null, string? traceId = null) =>
            new() { Success = false, Message = message, Errors = errors ?? [], TraceId = traceId };
    }
}
