using CreditScoring.Application.Models;

namespace CreditScoring.Application.Interfaces;

public interface IScoringService
{
    ScoringResult Evaluate(decimal monthlyIncome, decimal requestedAmount);
}
