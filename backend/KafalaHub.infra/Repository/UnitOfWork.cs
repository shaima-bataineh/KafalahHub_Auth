using KafalaHub.Core.Repository;
using KafalaHub.infra.Data;

namespace KafalaHub.infra.Repository;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public async Task ExecuteInTransactionAsync(Func<Task> operation)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync();

        await operation();

        await transaction.CommitAsync();
    }
}
