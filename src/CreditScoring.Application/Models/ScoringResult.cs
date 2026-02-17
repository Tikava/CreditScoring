namespace CreditScoring.Application.Models;

public sealed record ScoringResult(
    bool IsApproved,
    decimal MaxApprovedAmount
);
