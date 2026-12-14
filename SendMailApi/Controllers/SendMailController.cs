using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI.Common;
using SendMailApi.Models.Dtos;
using SendMailApi.Services.Interfaces;

namespace SendMailApi.Controllers
{
    [Route("mail")]
    [ApiController]
    public class SendMailController : ControllerBase
    {
        private readonly ISend _send;

        public SendMailController(ISend send)
        {
            _send = send;
        }

        [HttpPost]
        public async Task<IActionResult> SendMail([FromBody] SendMailDto sendMailDto)
        {
            await _send.SendEmail(sendMailDto);
            return StatusCode(201, new { message = "Email sikeresen elkuldve: ",result=sendMailDto });
        }
    }
}
