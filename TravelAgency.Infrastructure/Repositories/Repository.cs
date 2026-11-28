using Microsoft.EntityFrameworkCore;
using TravelAgency.Domain.Entities.Base;
using TravelAgency.Infrastructure.Data;

namespace TravelAgency.Infrastructure.Repositories;

/// <summary>
/// Классический CRUD для любой сущности с Guid Id.
/// Никакой бизнес-логики и проверок: только работа с БД.
/// </summary>
public class Repository<TEntity> where TEntity : BaseEntity
{
    protected readonly IDbContextFactory<TravelAgencyDbContext> ContextFactory;

    public Repository(IDbContextFactory<TravelAgencyDbContext> contextFactory)
    {
        ContextFactory = contextFactory;
    }

    public async Task<List<TEntity>> GetAllAsync()
    {
        await using var context = await ContextFactory.CreateDbContextAsync();
        return await context.Set<TEntity>().AsNoTracking().ToListAsync();
    }

    public async Task<TEntity?> GetByIdAsync(Guid id)
    {
        await using var context = await ContextFactory.CreateDbContextAsync();
        return await context.Set<TEntity>().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<TEntity> AddAsync(TEntity entity)
    {
        await using var context = await ContextFactory.CreateDbContextAsync();
        context.Set<TEntity>().Add(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(TEntity entity)
    {
        await using var context = await ContextFactory.CreateDbContextAsync();
        context.Set<TEntity>().Update(entity);
        await context.SaveChangesAsync();
    }

    /// <returns>true, если запись нашлась и удалена</returns>
    public async Task<bool> DeleteAsync(Guid id)
    {
        await using var context = await ContextFactory.CreateDbContextAsync();
        var entity = await context.Set<TEntity>().FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
            return false;

        context.Set<TEntity>().Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }
}
