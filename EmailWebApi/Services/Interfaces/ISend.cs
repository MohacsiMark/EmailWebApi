using EmailWebApi.Models.DTOs;

namespace EmailWebApi.Services.Interfaces
{
    public interface ISend
    {
        void SendMail(SendMailDTO sendMailDTO);
        Task<object> SaveEmail(SendMailDTO sendMailDTO);
    }
}
