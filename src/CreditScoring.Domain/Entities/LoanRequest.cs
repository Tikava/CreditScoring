namespace CreditScoring.Domain.Entities;

public class LoanRequest
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string IIN { get; set; } = string.Empty;

    public decimal MonthlyIncome { get; set; }

    public decimal RequestedAmount { get; set; }

    public string Status { get; set; } = "Pending";
}
