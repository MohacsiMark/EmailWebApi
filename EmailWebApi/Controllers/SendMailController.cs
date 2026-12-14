using EmailWebApi.Models.DTOs;
using EmailWebApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmailWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SendMailController : ControllerBase
    {
        private readonly ISend send;

        public SendMailController(ISend send)
        {
            this.send = send;
        }

        [HttpPost]
        public IActionResult SendMail(SendMailDTO sendMailDTO)
        {
            send.SendMail(sendMailDTO);
            return Ok();
        }
    }
}
