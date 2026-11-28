using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;
using TravelAgency.Infrastructure.Repositories;
using TravelAgency.Web.Exceptions;
using TravelAgency.Web.Models;

namespace TravelAgency.Web.Managers;

/// <summary>Бизнес-логика пользователей: проверяет данные, обращается к репозиторию, при ошибке бросает исключение.</summary>
public class UserManager
{
    private const int MinPasswordLength = 8;

    private readonly UserRepository _users;

    public UserManager(UserRepository users)
    {
        _users = users;
    }

    public async Task<UserResponse> RegisterAsync(RegisterRequest request)
    {
        var email = NormalizeEmail(request.Email);

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new BusinessException("Некорректный email");
        if (string.IsNullOrEmpty(request.Password) || request.Password.Length < MinPasswordLength)
            throw new BusinessException($"Пароль должен быть не короче {MinPasswordLength} символов");
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Surname))
            throw new BusinessException("Имя и фамилия обязательны");

        if (await _users.GetByEmailAsync(email) is not null)
            throw new BusinessException("Пользователь с таким email уже существует", StatusCodes.Status409Conflict);

        var user = new UserEntity
        {
            Email = email,
            PasswordHash = PasswordHasher.Hash(request.Password),
            Role = UserRoleEnum.Tourist, // самостоятельно регистрируется только турист
            Name = request.Name.Trim(),
            Surname = request.Surname.Trim(),
            Patronymic = string.IsNullOrWhiteSpace(request.Patronymic) ? null : request.Patronymic.Trim(),
            PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim()
        };

        await _users.AddAsync(user);
        return ToResponse(user);
    }

    public async Task<UserResponse> LoginAsync(LoginRequest request)
    {
        var user = await _users.GetByEmailAsync(NormalizeEmail(request.Email));

        // одно и то же сообщение для обоих случаев, чтобы не подсказывать, какие email есть в системе
        if (user is null || !PasswordHasher.Verify(request.Password ?? string.Empty, user.PasswordHash))
            throw new BusinessException("Неверный email или пароль", StatusCodes.Status401Unauthorized);

        return ToResponse(user);
    }

    public async Task<List<UserResponse>> GetAllAsync()
    {
        var users = await _users.GetAllAsync();
        return users.Select(ToResponse).ToList();
    }

    private static string NormalizeEmail(string? email) => (email ?? string.Empty).Trim().ToLowerInvariant();

    private static UserResponse ToResponse(UserEntity user) =>
        new(user.Id, user.Email, user.Name, user.Surname, user.Patronymic, user.PhoneNumber, user.Role.ToString());
}
