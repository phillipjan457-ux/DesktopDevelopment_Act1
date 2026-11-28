using EquipmentBorrowing.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace EquipmentBorrowing.Infrastructure.Persistence;

public class EfUnitOfWork : IUnitOfWork
{
    private readonly EquipmentBorrowingDbContext _context;

    public EfUnitOfWork(EquipmentBorrowingDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
    public async Task ExecuteInTransactionAsync(
    Func<CancellationToken, Task> operation,
    CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        try
        {
            await operation(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            try
            {
                await transaction.RollbackAsync(CancellationToken.None);
            }
            catch (Exception rollbackError)
            {
                // A failed commit may already have ended the transaction.
                // Preserve the original error for diagnosis and classification.
                System.Diagnostics.Trace.TraceWarning(
                    "Transaction rollback also failed ({0}).", rollbackError.GetType().Name);
            }
            throw;
        }
    }
}