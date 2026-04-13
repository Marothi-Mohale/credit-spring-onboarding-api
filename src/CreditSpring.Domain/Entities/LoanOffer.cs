namespace CreditSpring.Domain.Entities;

public class LoanOffer
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public Application Application { get; set; } = null!;

    public decimal ApprovedAmount { get; set; }
    public int TermMonths { get; set; }
    public decimal MonthlyRepayment { get; set; }
    public decimal InterestRate { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}