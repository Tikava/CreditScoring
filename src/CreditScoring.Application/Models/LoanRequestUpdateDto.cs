namespace CreditScoring.Application.Models;

public sealed record LoanRequestUpdateDto(
    string FullName,
    string IIN,
    decimal MonthlyIncome,
    decimal RequestedAmount
);
