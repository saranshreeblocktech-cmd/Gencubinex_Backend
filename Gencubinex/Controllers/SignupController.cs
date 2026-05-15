using Gencubinex.Models;
using Gencubinex.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gencubinex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SignupController : ControllerBase
    {
        private readonly SignupService _service;

        public SignupController(SignupService service)
        {
            _service = service;
        }

        [HttpPost("register")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Register([FromForm] SignupModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                return BadRequest(errors);
            }

            var result = await _service.Register(model);

            if (result)
                return Ok("Signup Success");

            return BadRequest("Signup Failed");
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("API Working");
        }
    }
}

