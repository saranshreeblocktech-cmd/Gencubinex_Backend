using Gencubinex.Models;
using Gencubinex.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Gencubinex.Controllers
{
    [ApiController]
    //[Route("api/order")]
    [Route("api/coin")]
    public class OrderController : ControllerBase
    {
        private readonly OrderRepository _repo;
        private readonly IWebHostEnvironment _env;

        public OrderController(OrderRepository repo,
            IWebHostEnvironment env)
        {
            _repo = repo;
            _env = env;
        }

        [HttpGet("file")]
        public IActionResult DownloadFile(string path, string name)
        {
            if (string.IsNullOrEmpty(path))
            {
                return NotFound("File path empty");
            }

            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), path);


            if (!System.IO.File.Exists(fullPath))
            {
                return NotFound("File not found");
            }

            var bytes = System.IO.File.ReadAllBytes(fullPath);

            return File(bytes, "application/octet-stream", name);
        }

        [HttpGet("pending")]
        public async Task<IActionResult> Pending()
        {
            return Ok(await _repo.GetPendingUsers());
        }


        [HttpGet("approved")]
        public async Task<IActionResult> Approved()
        {
            return Ok(await _repo.GetApprovedUsers());
        }

        [HttpGet("rejected")]
        public async Task<IActionResult> Rejected()
        {
            return Ok(await _repo.GetRejectedUsers());
        }

        [HttpGet("all")]
        public async Task<IActionResult> All()
        {
            return Ok(await _repo.GetPAllUsers());
        }

        [HttpGet("admin/all")]
        public async Task<IActionResult> GetAllHistory()
        {
            return Ok(await _repo.GetAllOrders());
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _repo.GetAll());
        }

        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] OrderModel model)
        {
            await _repo.UpdatePrice(model.CoinType, model.Latest);
            return Ok();
        }


        [HttpPost("update-status")]
        public async Task<IActionResult> UpdateStatus([FromBody] SignupModel model)
        {
            await _repo.UpdateStatusAll(model.Email,model.Status);
            return Ok();
        }

    }
}


