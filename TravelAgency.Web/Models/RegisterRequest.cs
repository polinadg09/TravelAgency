namespace TravelAgency.Web.Models;

public record RegisterRequest(
    string Email,
    string Password,
    string Name,
    string Surname,
    string? Patronymic,
    string? PhoneNumber);
