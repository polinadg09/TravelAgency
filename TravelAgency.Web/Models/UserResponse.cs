namespace TravelAgency.Web.Models;

/// <summary>Что отдаём наружу. PasswordHash сюда не попадает.</summary>
public record UserResponse(
    Guid Id,
    string Email,
    string Name,
    string Surname,
    string? Patronymic,
    string? PhoneNumber,
    string Role);
