using SendMailApi.Models.Dtos;

namespace SendMailApi.Services.Interfaces
{
    public interface ISend
    {
        Task SendEmail(SendMailDto mailDto);
    }
}
