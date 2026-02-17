using CreditScoring.Application.Interfaces;
using CreditScoring.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CreditScoring.Infrastructure.Persistence.Repositories;

public sealed class LoanRequestRepository : ILoanRequestRepository
{
    private readonly AppDbContext _dbContext;

    public LoanRequestRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(LoanRequest entity, CancellationToken cancellationToken)
    {
        await _dbContext.LoanRequests.AddAsync(entity, cancellationToken);
    }

    public Task<LoanRequest?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _dbContext.LoanRequests.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<LoanRequest>> ListAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.LoanRequests
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public void Remove(LoanRequest entity)
    {
        _dbContext.LoanRequests.Remove(entity);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
