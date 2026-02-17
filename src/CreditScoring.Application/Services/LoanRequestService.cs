using CreditScoring.Application.Interfaces;
using CreditScoring.Application.Models;
using CreditScoring.Domain.Entities;

namespace CreditScoring.Application.Services;

public sealed class LoanRequestService : ILoanRequestService
{
    private readonly ILoanRequestRepository _repository;
    private readonly IScoringService _scoringService;

    public LoanRequestService(ILoanRequestRepository repository, IScoringService scoringService)
    {
        _repository = repository;
        _scoringService = scoringService;
    }

    public async Task<LoanRequestDto> CreateAsync(LoanRequestCreateDto dto, CancellationToken cancellationToken)
    {
        var decision = _scoringService.Evaluate(dto.MonthlyIncome, dto.RequestedAmount);

        var entity = new LoanRequest
        {
            FullName = (dto.FullName ?? string.Empty).Trim(),
            IIN = (dto.IIN ?? string.Empty).Trim(),
            MonthlyIncome = dto.MonthlyIncome,
            RequestedAmount = dto.RequestedAmount,
            Status = decision.IsApproved ? "Approved" : "Rejected"
        };

        await _repository.AddAsync(entity, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return Map(entity);
    }

    public async Task<IReadOnlyList<LoanRequestDto>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await _repository.ListAsync(cancellationToken);
        return entities.Select(Map).ToArray();
    }

    public async Task<LoanRequestDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        return entity is null ? null : Map(entity);
    }

    public async Task<LoanRequestDto?> UpdateAsync(int id, LoanRequestUpdateDto dto, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        entity.FullName = (dto.FullName ?? string.Empty).Trim();
        entity.IIN = (dto.IIN ?? string.Empty).Trim();
        entity.MonthlyIncome = dto.MonthlyIncome;
        entity.RequestedAmount = dto.RequestedAmount;

        var decision = _scoringService.Evaluate(dto.MonthlyIncome, dto.RequestedAmount);
        entity.Status = decision.IsApproved ? "Approved" : "Rejected";

        await _repository.SaveChangesAsync(cancellationToken);

        return Map(entity);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        _repository.Remove(entity);
        await _repository.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static LoanRequestDto Map(LoanRequest entity) =>
        new(
            entity.Id,
            entity.FullName,
            entity.IIN,
            entity.MonthlyIncome,
            entity.RequestedAmount,
            entity.Status
        );
}
