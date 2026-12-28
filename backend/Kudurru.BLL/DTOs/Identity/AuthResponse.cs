namespace Kudurru.BLL.DTOs.Identity;

public record AuthResponse(
    string AccessTokenHash,
    string RefreshTokenHash,
    string UserId,
    string Username,
    string Email,
    string Role
    );