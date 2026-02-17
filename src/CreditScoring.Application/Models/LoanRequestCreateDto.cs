namespace CreditScoring.Application.Models;

public sealed record LoanRequestCreateDto(
    string FullName,
    string IIN,
    decimal MonthlyIncome,
    decimal RequestedAmount
);
