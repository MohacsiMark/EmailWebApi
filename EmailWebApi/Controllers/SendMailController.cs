using EmailWebApi.Models;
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

        private readonly SendmailContext _context;

        public SendMailController(ISend send, SendmailContext context)
        {
            this.send = send;
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> SendMail(SendMailDTO sendMailDTO)
        {
            send.SendMail(sendMailDTO);

            var email = new Email
            {
                Id = Guid.NewGuid(),
                To = sendMailDTO.To,
                Subject = sendMailDTO.Subject,
                Body = sendMailDTO.Body,
                RegTime = DateTime.Now
            };

            _context.Emails.Add(email);

            await _context.SaveChangesAsync();

            return Ok("Email sikeresen elküldve és elmentve!");
        }
    }
}
