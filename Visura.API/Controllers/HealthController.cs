using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Visura.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                status = "Healthy",
                message = "The API is running and healthy."
            });
        }
    }
}
