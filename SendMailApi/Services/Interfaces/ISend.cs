using SendMailApi.Models.Dtos;

namespace SendMailApi.Services.Interfaces
{
    public interface ISend
    {
        void SendEmail(SendMailDto mailDto);

    }
}
