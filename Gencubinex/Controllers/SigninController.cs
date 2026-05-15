using Microsoft.AspNetCore.Mvc;
using Gencubinex.Models;
using Gencubinex.Services;

namespace Gencubinex.Controllers
{
    [ApiController]
    [Route("api/signin")]
    public class SigninController : ControllerBase
    {
        private readonly SigninService _service;

        public SigninController(SigninService service)
        {
            _service = service;
        }

        // 🔥 LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] SigninModel model)
        {
            var result = await _service.Login(model);
            return Ok(result);
        }

        // 🔥 VERIFY OTP
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] SigninModel model)
        {
            var result = await _service.VerifyOtp(model);
            return Ok(result);
        }
    }
}