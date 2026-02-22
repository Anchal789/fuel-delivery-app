using Microsoft.AspNetCore.Mvc;

namespace FuelDelivery.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseController : ControllerBase
    {
        protected string TraceId => HttpContext.TraceIdentifier;

        protected string IpAddress =>
            Request.Headers.TryGetValue("X-Forwarded-For", out var ip)
                ? ip.ToString()
                : HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        protected string UserAgentString =>
            Request.Headers.UserAgent.ToString();

        protected Guid? CurrentUserId
        {
            get
            {
                var claim = User.FindFirst("userId")?.Value;
                return Guid.TryParse(claim, out var id) ? id : null;
            }
        }
    }
}
