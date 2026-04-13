namespace CreditSpring.Contracts.Applications;

public class ApplicationResponse
{
    public Guid ApplicationId { get; set; }
    public Guid ApplicantId { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    public string MaritalStatus { get; set; } = string.Empty;
    public int? Dependants { get; set; }
    public string ResidentialAddressLine1 { get; set; } = string.Empty;
    public string ResidentialAddressLine2 { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;

    public string EmploymentStatus { get; set; } = string.Empty;
    public string EmployerName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public decimal? MonthlyIncome { get; set; }
    public DateOnly? EmploymentStartDate { get; set; }
    public bool? IsPaidMonthly { get; set; }
    public string EmployerPhoneNumber { get; set; } = string.Empty;

    public decimal? RequestedAmount { get; set; }
    public int? RequestedTermMonths { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedUtc { get; set; }
    public DateTime UpdatedUtc { get; set; }
    public DateTime? SubmittedUtc { get; set; }
}