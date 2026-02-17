namespace CreditScoring.Application.Models;

public sealed record LoanRequestDto(
    int Id,
    string FullName,
    string IIN,
    decimal MonthlyIncome,
    decimal RequestedAmount,
    string Status
);
