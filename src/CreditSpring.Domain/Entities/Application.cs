using CreditSpring.Domain.Enums;

namespace CreditSpring.Domain.Entities;

public class Application
{
    public Guid Id { get; set; }
    public Guid ApplicantId { get; set; }
    public Applicant Applicant { get; set; } = null!;

    public decimal? RequestedAmount { get; set; }
    public int? RequestedTermMonths { get; set; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Draft;

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime? SubmittedUtc { get; set; }
}