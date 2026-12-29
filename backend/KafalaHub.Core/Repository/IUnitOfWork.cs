namespace KafalaHub.Core.Repository;

public interface IUnitOfWork
{
    Task ExecuteInTransactionAsync(Func<Task> operation);
}