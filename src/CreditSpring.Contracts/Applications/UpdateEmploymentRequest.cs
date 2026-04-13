namespace CreditSpring.Contracts.Applications;

public class UpdateEmploymentRequest
{
    public string EmploymentStatus { get; set; } = string.Empty;
    public string EmployerName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public decimal MonthlyIncome { get; set; }
    public DateOnly? EmploymentStartDate { get; set; }
    public bool IsPaidMonthly { get; set; }
    public string EmployerPhoneNumber { get; set; } = string.Empty;
}