// FuelDelivery.Application/Services/AuthServices/CurrentUserService.cs
using FuelDelivery.Application.Interfaces.IServices.IAuthServices;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace FuelDelivery.Application.Services.AuthServices
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _http;

        public CurrentUserService(IHttpContextAccessor http) => _http = http;

        // Fix: use LINQ instead of FindFirstValue (avoids missing extension method)
        public Guid? UserId
        {
            get
            {
                var val = _http.HttpContext?.User.Claims
                    .FirstOrDefault(c => c.Type == "userId")?.Value;
                return Guid.TryParse(val, out var id) ? id : null;
            }
        }

        public string? Email =>
            _http.HttpContext?.User.Claims
                .FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

        public bool IsAuthenticated =>
            _http.HttpContext?.User.Identity?.IsAuthenticated ?? false;
    }
}