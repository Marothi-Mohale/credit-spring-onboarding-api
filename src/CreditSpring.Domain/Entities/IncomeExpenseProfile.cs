namespace CreditSpring.Domain.Entities;

public class IncomeExpenseProfile
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public Application Application { get; set; } = null!;

    public decimal OtherIncome { get; set; }
    public decimal RentOrBond { get; set; }
    public decimal Utilities { get; set; }
    public decimal Transport { get; set; }
    public decimal Food { get; set; }
    public decimal OtherExpenses { get; set; }
}