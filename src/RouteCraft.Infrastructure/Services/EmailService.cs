using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RouteCraft.Application.Common.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace RouteCraft.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<bool> SendEmailVerificationCodeAsync(string email, string verificationCode)
    {
        try
        {
            var smtpHost = _configuration["EmailSettings:SmtpHost"];
            var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587");
            var smtpUsername = _configuration["EmailSettings:SmtpUsername"];
            var smtpPassword = _configuration["EmailSettings:SmtpPassword"];
            var fromEmail = _configuration["EmailSettings:FromEmail"] ?? smtpUsername;
            var fromName = _configuration["EmailSettings:FromName"] ?? "RouteCraft";

            if (string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(smtpUsername) || string.IsNullOrEmpty(smtpPassword))
            {
                _logger.LogWarning("Email settings not configured. Email will not be sent.");
                return false;
            }

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(fromName, fromEmail));
            message.To.Add(new MailboxAddress("", email));
            message.Subject = "RouteCraft - Email Verification Code";

            var bodyBuilder = new BodyBuilder();
            
            var htmlContent = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #1C4633; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9f9f9; padding: 30px; border-radius: 0 0 5px 5px; }}
        .code {{ background-color: #DA922B; color: white; font-size: 32px; font-weight: bold; padding: 20px; text-align: center; letter-spacing: 5px; border-radius: 5px; margin: 20px 0; }}
        .footer {{ text-align: center; margin-top: 20px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>RouteCraft</h1>
        </div>
        <div class='content'>
            <h2>Email Verification</h2>
            <p>Hello,</p>
            <p>To create your RouteCraft account, please use the following verification code:</p>
            <div class='code'>{verificationCode}</div>
            <p>This code is valid for 15 minutes.</p>
            <p>If you did not request this, you can safely ignore this email.</p>
        </div>
        <div class='footer'>
            <p>© 2026 RouteCraft. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";

            var plainTextContent = $"Hello,\n\nYour RouteCraft verification code is: {verificationCode}\n\nThis code is valid for 15 minutes.\n\nIf you did not request this, you can safely ignore this email.";

            bodyBuilder.HtmlBody = htmlContent;
            bodyBuilder.TextBody = plainTextContent;
            
            message.Body = bodyBuilder.ToMessageBody();

            using (var client = new SmtpClient())
            {
                await client.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(smtpUsername, smtpPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }

            _logger.LogInformation($"Email verification code sent successfully to {email}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending email verification code to {email}");
            return false;
        }
    }

    public async Task<bool> SendPasswordResetCodeAsync(string email, string resetCode)
    {
        try
        {
            var smtpHost = _configuration["EmailSettings:SmtpHost"];
            var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587");
            var smtpUsername = _configuration["EmailSettings:SmtpUsername"];
            var smtpPassword = _configuration["EmailSettings:SmtpPassword"];
            var fromEmail = _configuration["EmailSettings:FromEmail"] ?? smtpUsername;
            var fromName = _configuration["EmailSettings:FromName"] ?? "RouteCraft";

            if (string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(smtpUsername) || string.IsNullOrEmpty(smtpPassword))
            {
                _logger.LogWarning("Email settings not configured. Email will not be sent.");
                return false;
            }

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(fromName, fromEmail));
            message.To.Add(new MailboxAddress("", email));
            message.Subject = "RouteCraft - Password Reset Code";

            var bodyBuilder = new BodyBuilder();
            
            var htmlContent = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #1C4633; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9f9f9; padding: 30px; border-radius: 0 0 5px 5px; }}
        .code {{ background-color: #DA922B; color: white; font-size: 32px; font-weight: bold; padding: 20px; text-align: center; letter-spacing: 5px; border-radius: 5px; margin: 20px 0; }}
        .warning {{ background-color: #fff3cd; border: 1px solid #ffc107; padding: 15px; border-radius: 5px; margin: 15px 0; }}
        .footer {{ text-align: center; margin-top: 20px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>RouteCraft</h1>
        </div>
        <div class='content'>
            <h2>Password Reset Request</h2>
            <p>Hello,</p>
            <p>We received a request to reset your RouteCraft account password. Use the following code to reset your password:</p>
            <div class='code'>{resetCode}</div>
            <p>This code is valid for <strong>15 minutes</strong>.</p>
            <div class='warning'>
                <strong>⚠️ Security Notice:</strong> If you did not request a password reset, please ignore this email. Your password will remain unchanged.
            </div>
        </div>
        <div class='footer'>
            <p>© 2026 RouteCraft. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";

            var plainTextContent = $"Hello,\n\nWe received a request to reset your RouteCraft account password.\n\nYour password reset code is: {resetCode}\n\nThis code is valid for 15 minutes.\n\nIf you did not request this, you can safely ignore this email.";

            bodyBuilder.HtmlBody = htmlContent;
            bodyBuilder.TextBody = plainTextContent;
            
            message.Body = bodyBuilder.ToMessageBody();

            using (var client = new SmtpClient())
            {
                await client.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(smtpUsername, smtpPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }

            _logger.LogInformation($"Password reset code sent successfully to {email}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending password reset code to {email}");
            return false;
        }
    }
}
