using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWT_api.Controllers
{
    [Route("api/home")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        [Authorize]
        public IActionResult DashBoard()
        {
            return Ok(new { Message = "Welcome!" });
        }
    }
}
