namespace RouteCraft.Application.Common.Interfaces;

public interface IEmailService
{
    Task<bool> SendEmailVerificationCodeAsync(string email, string verificationCode);
}




