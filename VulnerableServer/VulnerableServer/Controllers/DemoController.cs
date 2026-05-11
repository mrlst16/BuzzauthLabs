using Microsoft.AspNetCore.Mvc;

namespace VulnerableServer.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DemoController : ControllerBase
    {
        [HttpPost("echo")]
        public async Task<IActionResult> EchoAsync([FromBody] string input)
        {
            return Ok($"You sent: {input}");
        }
    }
}
