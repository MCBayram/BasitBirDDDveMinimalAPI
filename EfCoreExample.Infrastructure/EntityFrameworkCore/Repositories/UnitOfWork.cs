using EfCoreExample.Domain.Abstractions;

namespace EfCoreExample.Infrastructure.EntityFrameworkCore.Repositories;

internal sealed class UnitOfWork(ApplicationDbContext dbContext): IUnitOfWork
{
    public async Task SaveChangesAsync()
    {
        await dbContext.SaveChangesAsync();
    }
}