namespace RouteCraft.Application.DTOs.Auth;

public class ResendVerificationCodeResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string> Errors { get; set; } = new();
}




