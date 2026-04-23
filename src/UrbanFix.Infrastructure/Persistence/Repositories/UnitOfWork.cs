using UrbanFix.Domain.Interfaces;
using UrbanFix.Infrastructure.Persistence.DbContext;

namespace UrbanFix.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly UrbanFixDbContext _context;

    public UnitOfWork(UrbanFixDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
