using CreditScoring.Application.Interfaces;
using CreditScoring.Application.Models;

namespace CreditScoring.Application.Services;

public sealed class ScoringService : IScoringService
{
    private const decimal ApprovalRate = 0.35m;

    public ScoringResult Evaluate(decimal monthlyIncome, decimal requestedAmount)
    {
        if (monthlyIncome <= 0 || requestedAmount <= 0)
        {
            return new ScoringResult(false, 0m);
        }

        var maxApprovedAmount = monthlyIncome * 12m * ApprovalRate;
        var isApproved = requestedAmount <= maxApprovedAmount;

        return new ScoringResult(isApproved, maxApprovedAmount);
    }
}
