using Gencubinex.Models;
using Gencubinex.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Gencubinex.Controllers
{
    [ApiController]
    [Route("api/message")]

    public class MessageController : Controller
    {
        private readonly IMessageRepository _repo;

        public MessageController(IMessageRepository repo)
        {
            _repo = repo;
        }

        [HttpPost("send")]
        public async Task<IActionResult> Send(MessageModel model)
        {
            await _repo.SendMessage(model);
            return Ok();
        }

        [HttpGet("inbox/{email}")]
        public async Task<IActionResult> Inbox(string email)
        {
            return Ok(await _repo.GetInbox(email));
        }

        [HttpGet("sent/{email}")]
        public async Task<IActionResult> Sent(string email)
        {
            return Ok(await _repo.GetSent(email));
        }

       

        [HttpGet("trash/{email}")]
        public async Task<IActionResult> Trash(string email)
        {
            return Ok(await _repo.GetTrash(email));
        }

        [HttpPut("trash/{id}")]
        public async Task<IActionResult> MoveTrash(int id)
        {
            await _repo.MoveToTrash(id);
            return Ok();
        }

        [HttpPut("read/{id}")]
        public async Task<IActionResult> Read(int id)
        {
            await _repo.MarkAsRead(id);
            return Ok();
        }

        [HttpPut("move-trash/{id}")]
        public async Task<IActionResult> MoveToTrash(int id)
        {
            var result = await _repo.MoveToTrash1(id);

            if (result > 0)
            {
                return Ok("Moved To Trash");
            }

            return BadRequest();
        }


        [HttpGet("drafts/{email}")]
        public async Task<IActionResult> GetDrafts(string email)
        {
            var result = await _repo.GetDrafts(email);
            return Ok(result);
        }
    }
}
