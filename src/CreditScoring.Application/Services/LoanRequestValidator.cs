using CreditScoring.Application.Interfaces;
using CreditScoring.Application.Models;

namespace CreditScoring.Application.Services;

public sealed class LoanRequestValidator : ILoanRequestValidator
{
    public Dictionary<string, string[]> Validate(LoanRequestCreateDto dto) =>
        ValidateCore(dto.FullName, dto.IIN, dto.MonthlyIncome, dto.RequestedAmount);

    public Dictionary<string, string[]> Validate(LoanRequestUpdateDto dto) =>
        ValidateCore(dto.FullName, dto.IIN, dto.MonthlyIncome, dto.RequestedAmount);

    private static Dictionary<string, string[]> ValidateCore(string fullName, string iin, decimal monthlyIncome, decimal requestedAmount)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(fullName))
        {
            errors["FullName"] = new[] { "FullName is required." };
        }

        var normalizedIin = (iin ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(normalizedIin))
        {
            errors["IIN"] = new[] { "IIN is required." };
        }
        else if (normalizedIin.Length != 12 || !normalizedIin.All(char.IsDigit))
        {
            errors["IIN"] = new[] { "IIN must be 12 digits." };
        }

        if (monthlyIncome <= 0)
        {
            errors["MonthlyIncome"] = new[] { "MonthlyIncome must be greater than 0." };
        }

        if (requestedAmount <= 0)
        {
            errors["RequestedAmount"] = new[] { "RequestedAmount must be greater than 0." };
        }

        return errors;
    }
}
