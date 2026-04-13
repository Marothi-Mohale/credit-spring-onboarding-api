namespace CreditSpring.Domain.Enums;

public enum ApplicationStatus
{
    Draft = 1,
    InProgress = 2,
    Submitted = 3,
    UnderReview = 4,
    AffordabilityPassed = 5,
    AffordabilityFailed = 6,
    OfferGenerated = 7,
    Approved = 8,
    Declined = 9
}