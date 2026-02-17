using CreditScoring.Domain.Entities;

namespace CreditScoring.Application.Interfaces;

public interface ILoanRequestRepository
{
    Task AddAsync(LoanRequest entity, CancellationToken cancellationToken);
    Task<LoanRequest?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<LoanRequest>> ListAsync(CancellationToken cancellationToken);
    void Remove(LoanRequest entity);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
