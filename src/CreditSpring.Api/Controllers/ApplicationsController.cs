using CreditSpring.Contracts.Applications;
using CreditSpring.Domain.Entities;
using CreditSpring.Domain.Enums;
using CreditSpring.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoanApplication = CreditSpring.Domain.Entities.Application;

namespace CreditSpring.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ApplicationsController : ControllerBase
{
    private readonly CreditSpringDbContext _dbContext;

    public ApplicationsController(CreditSpringDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApplicationResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApplicationResponse>> CreateApplication(
        [FromBody] CreateApplicationRequest request,
        CancellationToken cancellationToken)
    {
        var applicant = new Applicant
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            IdNumber = request.IdNumber,
            DateOfBirth = request.DateOfBirth,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber
        };

        var application = new LoanApplication
        {
            Id = Guid.NewGuid(),
            ApplicantId = applicant.Id,
            Applicant = applicant,
            Status = ApplicationStatus.Draft,
            CreatedUtc = DateTime.UtcNow,
            UpdatedUtc = DateTime.UtcNow
        };

        var statusHistory = new ApplicationStatusHistory
        {
            Id = Guid.NewGuid(),
            ApplicationId = application.Id,
            Application = application,
            Status = ApplicationStatus.Draft,
            ChangedUtc = DateTime.UtcNow,
            Notes = "Application created."
        };

        var auditEvent = new AuditEvent
        {
            Id = Guid.NewGuid(),
            ApplicationId = application.Id,
            EventType = "ApplicationCreated",
            Description = $"Application {application.Id} was created.",
            OccurredUtc = DateTime.UtcNow
        };

        _dbContext.Applicants.Add(applicant);
        _dbContext.Applications.Add(application);
        _dbContext.ApplicationStatusHistories.Add(statusHistory);
        _dbContext.AuditEvents.Add(auditEvent);

        await _dbContext.SaveChangesAsync(cancellationToken);

        var response = new ApplicationResponse
        {
            ApplicationId = application.Id,
            ApplicantId = applicant.Id,
            FirstName = applicant.FirstName,
            LastName = applicant.LastName,
            IdNumber = applicant.IdNumber,
            DateOfBirth = applicant.DateOfBirth,
            Email = applicant.Email,
            PhoneNumber = applicant.PhoneNumber,
            RequestedAmount = application.RequestedAmount,
            RequestedTermMonths = application.RequestedTermMonths,
            Status = application.Status.ToString(),
            CreatedUtc = application.CreatedUtc,
            UpdatedUtc = application.UpdatedUtc,
            SubmittedUtc = application.SubmittedUtc,

            MaritalStatus = applicant.MaritalStatus,
            Dependants = applicant.Dependants,
            ResidentialAddressLine1 = applicant.ResidentialAddressLine1,
            ResidentialAddressLine2 = applicant.ResidentialAddressLine2,
            City = applicant.City,
            Province = applicant.Province,
            PostalCode = applicant.PostalCode,
        };

        return CreatedAtAction(nameof(GetApplicationById), new { id = application.Id }, response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApplicationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApplicationResponse>> GetApplicationById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var application = await _dbContext.Applications
            .Include(x => x.Applicant)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            var employment = await _dbContext.EmploymentDetails
                .FirstOrDefaultAsync(x => x.ApplicationId == id, cancellationToken);

        if (application is null)
        {
            return NotFound();
        }

        var response = new ApplicationResponse
        {
            ApplicationId = application.Id,
            ApplicantId = application.ApplicantId,
            FirstName = application.Applicant.FirstName,
            LastName = application.Applicant.LastName,
            IdNumber = application.Applicant.IdNumber,
            DateOfBirth = application.Applicant.DateOfBirth,
            Email = application.Applicant.Email,
            PhoneNumber = application.Applicant.PhoneNumber,
            RequestedAmount = application.RequestedAmount,
            RequestedTermMonths = application.RequestedTermMonths,
            Status = application.Status.ToString(),
            CreatedUtc = application.CreatedUtc,
            UpdatedUtc = application.UpdatedUtc,
            SubmittedUtc = application.SubmittedUtc,
            MaritalStatus = application.Applicant.MaritalStatus,
            Dependants = application.Applicant.Dependants,
            ResidentialAddressLine1 = application.Applicant.ResidentialAddressLine1,
            ResidentialAddressLine2 = application.Applicant.ResidentialAddressLine2,
            City = application.Applicant.City,
            Province = application.Applicant.Province,
            PostalCode = application.Applicant.PostalCode,
        };

        return Ok(response);
    }

    [HttpPatch("{id:guid}/personal-details")]
[ProducesResponseType(typeof(ApplicationResponse), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<ActionResult<ApplicationResponse>> UpdatePersonalDetails(
    Guid id,
    [FromBody] UpdatePersonalDetailsRequest request,
    CancellationToken cancellationToken)
{
    var application = await _dbContext.Applications
        .Include(x => x.Applicant)
        .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    if (application is null)
    {
        return NotFound();
    }

    application.Applicant.FirstName = request.FirstName;
    application.Applicant.LastName = request.LastName;
    application.Applicant.IdNumber = request.IdNumber;
    application.Applicant.DateOfBirth = request.DateOfBirth;
    application.Applicant.Email = request.Email;
    application.Applicant.PhoneNumber = request.PhoneNumber;
    application.Applicant.MaritalStatus = request.MaritalStatus;
    application.Applicant.Dependants = request.Dependants;
    application.Applicant.ResidentialAddressLine1 = request.ResidentialAddressLine1;
    application.Applicant.ResidentialAddressLine2 = request.ResidentialAddressLine2;
    application.Applicant.City = request.City;
    application.Applicant.Province = request.Province;
    application.Applicant.PostalCode = request.PostalCode;

    application.UpdatedUtc = DateTime.UtcNow;

    if (application.Status == ApplicationStatus.Draft)
    {
        application.Status = ApplicationStatus.InProgress;

        _dbContext.ApplicationStatusHistories.Add(new ApplicationStatusHistory
        {
            Id = Guid.NewGuid(),
            ApplicationId = application.Id,
            Status = ApplicationStatus.InProgress,
            ChangedUtc = DateTime.UtcNow,
            Notes = "Personal details captured."
        });
    }

    _dbContext.AuditEvents.Add(new AuditEvent
    {
        Id = Guid.NewGuid(),
        ApplicationId = application.Id,
        EventType = "PersonalDetailsUpdated",
        Description = $"Personal details updated for application {application.Id}.",
        OccurredUtc = DateTime.UtcNow
    });

    await _dbContext.SaveChangesAsync(cancellationToken);

    var response = new ApplicationResponse
    {
        ApplicationId = application.Id,
        ApplicantId = application.ApplicantId,
        FirstName = application.Applicant.FirstName,
        LastName = application.Applicant.LastName,
        IdNumber = application.Applicant.IdNumber,
        DateOfBirth = application.Applicant.DateOfBirth,
        Email = application.Applicant.Email,
        PhoneNumber = application.Applicant.PhoneNumber,
        MaritalStatus = application.Applicant.MaritalStatus,
        Dependants = application.Applicant.Dependants,
        ResidentialAddressLine1 = application.Applicant.ResidentialAddressLine1,
        ResidentialAddressLine2 = application.Applicant.ResidentialAddressLine2,
        City = application.Applicant.City,
        Province = application.Applicant.Province,
        PostalCode = application.Applicant.PostalCode,
        RequestedAmount = application.RequestedAmount,
        RequestedTermMonths = application.RequestedTermMonths,
        Status = application.Status.ToString(),
        CreatedUtc = application.CreatedUtc,
        UpdatedUtc = application.UpdatedUtc,
        SubmittedUtc = application.SubmittedUtc
    };

    return Ok(response);
}
}