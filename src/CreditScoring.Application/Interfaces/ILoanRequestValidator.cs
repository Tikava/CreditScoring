using CreditScoring.Application.Models;

namespace CreditScoring.Application.Interfaces;

public interface ILoanRequestValidator
{
    Dictionary<string, string[]> Validate(LoanRequestCreateDto dto);
    Dictionary<string, string[]> Validate(LoanRequestUpdateDto dto);
}
