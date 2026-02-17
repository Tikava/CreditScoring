using CreditScoring.Application.Models;

namespace CreditScoring.Application.Interfaces;

public interface ILoanRequestService
{
    Task<LoanRequestDto> CreateAsync(LoanRequestCreateDto dto, CancellationToken cancellationToken);
    Task<IReadOnlyList<LoanRequestDto>> ListAsync(CancellationToken cancellationToken);
    Task<LoanRequestDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<LoanRequestDto?> UpdateAsync(int id, LoanRequestUpdateDto dto, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
