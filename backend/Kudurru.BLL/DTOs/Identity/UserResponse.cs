namespace Kudurru.BLL.DTOs.Identity;

public record UserResponse(
    string Id,
    string Username,
    string Email,
    string Role
    );