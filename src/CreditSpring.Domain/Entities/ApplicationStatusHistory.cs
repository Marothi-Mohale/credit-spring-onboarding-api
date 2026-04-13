using CreditSpring.Domain.Enums;

namespace CreditSpring.Domain.Entities;

public class ApplicationStatusHistory
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public Application Application { get; set; } = null!;

    public ApplicationStatus Status { get; set; }
    public DateTime ChangedUtc { get; set; } = DateTime.UtcNow;
    public string Notes { get; set; } = string.Empty;
}