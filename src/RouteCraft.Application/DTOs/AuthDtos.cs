namespace RouteCraft.Application.DTOs;

public record LoginDto(string Email, string Password);

public record RegisterDto(string Email, string Password, string FullName, string Username);

public record AuthResponseDto(string Id, string Email, string FullName, string Token);