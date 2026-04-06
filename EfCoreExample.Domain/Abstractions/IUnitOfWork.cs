namespace EfCoreExample.Domain.Abstractions;

public interface IUnitOfWork
{
    Task SaveChangesAsync();
}