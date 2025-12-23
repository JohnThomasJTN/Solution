using Domain.Entities;

namespace Application.Services.Email
{
    public interface IEmailSenderService<TUser> where TUser : class
    {
        Task SendConfirmationLinkAsync(TUser user, string email, string confirmationLink);
        Task SendPasswordResetCodeAsync(TUser user, string email, string resetCode);
        Task SendPasswordResetLinkAsync(TUser user, string email, string resetLink);
    }
}
