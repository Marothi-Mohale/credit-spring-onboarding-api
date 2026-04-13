using CreditSpring.Domain.Enums;

namespace CreditSpring.Domain.Entities;

public class EmploymentDetail
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public Application Application { get; set; } = null!;

    public EmploymentStatus EmploymentStatus { get; set; }
    public string EmployerName { get; set; } = string.Empty;
    public decimal MonthlyIncome { get; set; }
    public DateOnly? EmploymentStartDate { get; set; }
}