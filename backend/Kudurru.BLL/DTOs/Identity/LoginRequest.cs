namespace Kudurru.BLL.DTOs.Identity;

public record LoginRequest(
    string? Email,
    string? Username,
    string Password
    );