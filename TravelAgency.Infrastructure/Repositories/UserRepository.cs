using Microsoft.EntityFrameworkCore;
using TravelAgency.Domain.Entities;
using TravelAgency.Infrastructure.Data;

namespace TravelAgency.Infrastructure.Repositories;

/// <summary>CRUD пользователей плюс запрос, который нужен для регистрации и логина.</summary>
public class UserRepository : Repository<UserEntity>
{
    public UserRepository(IDbContextFactory<TravelAgencyDbContext> contextFactory) : base(contextFactory)
    {
    }

    public async Task<UserEntity?> GetByEmailAsync(string email)
    {
        await using var context = await ContextFactory.CreateDbContextAsync();
        return await context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Email == email);
    }
}
