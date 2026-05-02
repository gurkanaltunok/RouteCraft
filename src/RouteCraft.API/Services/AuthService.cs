using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs.Auth;
using RouteCraft.Domain.Entities;
using RouteCraft.Infrastructure.Authentication;
using RouteCraft.Infrastructure.Persistence;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RouteCraft.API.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly JwtSettings _jwtSettings;
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<AuthService>? _logger;

    public AuthService(
        UserManager<AppUser> userManager,
        RoleManager<Role> roleManager,
        SignInManager<AppUser> signInManager,
        IOptions<JwtSettings> jwtOptions,
        ApplicationDbContext context,
        IEmailService emailService,
        ILogger<AuthService>? logger = null)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _signInManager = signInManager;
        _jwtSettings = jwtOptions.Value;
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null || !user.IsActive)
        {
            return null;
        }

        // Email verification is optional for login - users can login without verifying email

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            return null;
        }

        var token = await GenerateJwtTokenAsync(user);
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes); // Token expiration from JwtSettings

        return new LoginResponse
        {
            Token = token,
            Email = user.Email ?? string.Empty,
            UserId = user.Id,
            ExpiresAt = expiresAt
        };
    }

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
    {
        var response = new RegisterResponse();

        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
        {
            response.Errors.Add("This email address is already in use.");
            response.Success = false;
            return response;
        }

        var user = new AppUser
        {
            UserName = request.UserName,
            Email = request.Email,
            EmailConfirmed = false, // Email not confirmed yet
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        
        if (result.Succeeded)
        {
            // Ensure User role exists and assign to new user
            var userRoleExistsInDb = await _roleManager.RoleExistsAsync("User");
            if (!userRoleExistsInDb)
            {
                // Create User role with RoleID=1
                var userRole = new Role { Name = "User", RoleID = 1 };
                userRole.Id = "1";
                userRole.NormalizedName = "USER";
                await _roleManager.CreateAsync(userRole);
            }
            else
            {
                // Update existing User role to ensure RoleID=1
                var userRole = await _roleManager.FindByNameAsync("User");
                if (userRole != null && userRole.RoleID != 1)
                {
                    userRole.RoleID = 1;
                    if (string.IsNullOrEmpty(userRole.Id))
                    {
                        userRole.Id = "1";
                    }
                    await _roleManager.UpdateAsync(userRole);
                }
            }
            
            // Add user to User role
            var userRoleExists = await _userManager.IsInRoleAsync(user, "User");
            if (!userRoleExists)
            {
                await _userManager.AddToRoleAsync(user, "User");
            }

            // User registered successfully - email verification is optional and can be done from profile page
            response.Success = true;
            response.UserId = user.Id;
            response.Email = user.Email ?? string.Empty;
            response.UserName = user.UserName ?? string.Empty;
        }
        else
        {
            response.Success = false;
            response.Errors.AddRange(result.Errors.Select(e => e.Description));
        }

        return response;
    }

    public async Task<VerifyEmailResponse> VerifyEmailAsync(string email, string verificationCode)
    {
        var response = new VerifyEmailResponse();

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            response.Success = false;
            response.Errors.Add("User not found.");
            return response;
        }

        if (user.EmailConfirmed)
        {
            response.Success = true;
            response.Message = "Email is already verified.";
            return response;
        }

        if (string.IsNullOrEmpty(user.EmailVerificationCode) || user.EmailVerificationCodeExpiry == null)
        {
            response.Success = false;
            response.Errors.Add("Verification code not found. Please request a new code.");
            return response;
        }

        if (user.EmailVerificationCodeExpiry < DateTime.UtcNow)
        {
            response.Success = false;
            response.Errors.Add("Verification code has expired. Please request a new code.");
            return response;
        }

        if (user.EmailVerificationCode != verificationCode)
        {
            response.Success = false;
            response.Errors.Add("Invalid verification code.");
            return response;
        }

        // Verify email
        user.EmailConfirmed = true;
        user.EmailVerificationCode = null;
        user.EmailVerificationCodeExpiry = null;

        var updateResult = await _userManager.UpdateAsync(user);
        if (updateResult.Succeeded)
        {
            response.Success = true;
            response.Message = "Email verified successfully.";
        }
        else
        {
            response.Success = false;
            response.Errors.AddRange(updateResult.Errors.Select(e => e.Description));
        }

        return response;
    }

    public async Task<ResendVerificationCodeResponse> ResendVerificationCodeAsync(string email)
    {
        var response = new ResendVerificationCodeResponse();

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            response.Success = false;
            response.Errors.Add("User not found.");
            return response;
        }

        if (user.EmailConfirmed)
        {
            response.Success = false;
            response.Errors.Add("Email is already verified.");
            return response;
        }

        // Generate new verification code
        var verificationCode = GenerateVerificationCode();
        var codeExpiry = DateTime.UtcNow.AddMinutes(15);

        user.EmailVerificationCode = verificationCode;
        user.EmailVerificationCodeExpiry = codeExpiry;

        var updateResult = await _userManager.UpdateAsync(user);
        if (updateResult.Succeeded)
        {
            var emailSent = await _emailService.SendEmailVerificationCodeAsync(user.Email!, verificationCode);
            if (emailSent)
            {
                response.Success = true;
                response.Message = "Verification code sent successfully.";
            }
            else
            {
                response.Success = false;
                response.Errors.Add("Failed to send verification email. Please try again later.");
                _logger?.LogWarning($"Failed to resend verification email to {user.Email}");
            }
        }
        else
        {
            response.Success = false;
            response.Errors.AddRange(updateResult.Errors.Select(e => e.Description));
        }

        return response;
    }

    public async Task<UserEmailStatusResponse> GetUserEmailStatusAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            throw new InvalidOperationException("User not found.");
        }

        return new UserEmailStatusResponse
        {
            Email = user.Email ?? string.Empty,
            EmailVerified = user.EmailConfirmed
        };
    }

    public async Task<ForgotPasswordResponse> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        var response = new ForgotPasswordResponse();

        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null || !user.IsActive)
        {
            // For security reasons, don't reveal if email exists
            response.Success = true;
            response.Message = "If an account with this email exists, a password reset code has been sent.";
            return response;
        }

        // Generate reset code
        var resetCode = GenerateVerificationCode();
        var codeExpiry = DateTime.UtcNow.AddMinutes(15);

        // Store reset code in user (reusing email verification fields for password reset)
        user.EmailVerificationCode = resetCode;
        user.EmailVerificationCodeExpiry = codeExpiry;

        var updateResult = await _userManager.UpdateAsync(user);
        if (updateResult.Succeeded)
        {
            var emailSent = await _emailService.SendPasswordResetCodeAsync(user.Email!, resetCode);
            if (emailSent)
            {
                response.Success = true;
                response.Message = "If an account with this email exists, a password reset code has been sent.";
            }
            else
            {
                response.Success = false;
                response.Errors.Add("Failed to send password reset email. Please try again later.");
                _logger?.LogWarning($"Failed to send password reset email to {user.Email}");
            }
        }
        else
        {
            response.Success = false;
            response.Errors.AddRange(updateResult.Errors.Select(e => e.Description));
        }

        return response;
    }

    public async Task<VerifyResetCodeResponse> VerifyResetCodeAsync(VerifyResetCodeRequest request)
    {
        var response = new VerifyResetCodeResponse();

        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            response.Success = false;
            response.Errors.Add("Invalid email or reset code.");
            return response;
        }

        if (string.IsNullOrEmpty(user.EmailVerificationCode) || user.EmailVerificationCodeExpiry == null)
        {
            response.Success = false;
            response.Errors.Add("No password reset request found. Please request a new code.");
            return response;
        }

        if (user.EmailVerificationCodeExpiry < DateTime.UtcNow)
        {
            response.Success = false;
            response.Errors.Add("Reset code has expired. Please request a new code.");
            return response;
        }

        if (user.EmailVerificationCode != request.ResetCode)
        {
            response.Success = false;
            response.Errors.Add("Invalid reset code.");
            return response;
        }

        response.Success = true;
        response.Message = "Reset code verified successfully.";
        return response;
    }

    public async Task<ResetPasswordResponse> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var response = new ResetPasswordResponse();

        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            response.Success = false;
            response.Errors.Add("Invalid email or reset code.");
            return response;
        }

        if (string.IsNullOrEmpty(user.EmailVerificationCode) || user.EmailVerificationCodeExpiry == null)
        {
            response.Success = false;
            response.Errors.Add("No password reset request found. Please request a new code.");
            return response;
        }

        if (user.EmailVerificationCodeExpiry < DateTime.UtcNow)
        {
            response.Success = false;
            response.Errors.Add("Reset code has expired. Please request a new code.");
            return response;
        }

        if (user.EmailVerificationCode != request.ResetCode)
        {
            response.Success = false;
            response.Errors.Add("Invalid reset code.");
            return response;
        }

        // Reset password
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var resetResult = await _userManager.ResetPasswordAsync(user, token, request.NewPassword);

        if (resetResult.Succeeded)
        {
            // Clear the reset code
            user.EmailVerificationCode = null;
            user.EmailVerificationCodeExpiry = null;
            await _userManager.UpdateAsync(user);

            response.Success = true;
            response.Message = "Password has been reset successfully. You can now login with your new password.";
        }
        else
        {
            response.Success = false;
            response.Errors.AddRange(resetResult.Errors.Select(e => e.Description));
        }

        return response;
    }

    private string GenerateVerificationCode()
    {
        var random = new Random();
        return random.Next(100000, 999999).ToString(); // 6-digit code
    }

    private async Task<string> GenerateJwtTokenAsync(AppUser user)
    {
        // Use the same JwtSettings instance that validation uses (from IOptions)
        var secretKey = _jwtSettings.SecretKey;
        var issuer = _jwtSettings.Issuer;
        var audience = _jwtSettings.Audience;
        var expiryMinutes = _jwtSettings.ExpiryMinutes;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(System.Security.Claims.ClaimTypes.NameIdentifier, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName ?? string.Empty),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        // Add role claims
        var roles = await _userManager.GetRolesAsync(user);
        foreach (var role in roles)
        {
            claims.Add(new Claim(System.Security.Claims.ClaimTypes.Role, role));
        }

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        
        // Log token details for debugging
        _logger?.LogInformation("Generated JWT Token - Issuer: {Issuer}, Audience: {Audience}, Expires: {Expires}, UserId: {UserId}, Roles: {Roles}",
            issuer, audience, DateTime.UtcNow.AddMinutes(expiryMinutes), user.Id, string.Join(", ", roles));
        
        return tokenString;
    }
}


