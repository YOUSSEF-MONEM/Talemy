using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Talemy.API.Controllers
{
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        protected int GetCurrentUserId()
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            if (claim is null || !int.TryParse(claim, out var userId))
                throw new UnauthorizedAccessException("توكن غير صالح");
            return userId;
        }
    }
}
