namespace CreditSpring.Domain.Entities;

public class Applicant
{
    public Guid Id { get; set; }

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
}