using DVLD.Domain.Common;
using DVLD.Domain.Common.Results;
using DVLD.Domain.Models.Errors;

namespace DVLD.Domain.Models;

public sealed class License : AuditableEntity
{
    public DateTime IssueDate { get; private set; }
    public DateTime ExpirationDate { get; private set; }
    public decimal PaidFees { get; private set; }
    public bool IsActive { get; private set; }
    public string? Notes { get; private set; }
    public string? IssueReason { get; private set; }

    public Guid ApplicationId { get; }
    public Application? Application { get; set; }

    public Guid DriverId { get; }
    public Driver? Driver { get; set; }

    public Guid LicenseClassId { get; }
    public LicenseClass? LicenseClass { get; set; }

    private readonly List<DetainedLicense> _detainedLicenses = [];
    public IEnumerable<DetainedLicense> DetainedLicenses => _detainedLicenses.AsReadOnly();

    private License() { }

    public License(
        Guid id,
        Guid applicationId,
        Guid licenseClassId,
        DateTime issueDate,
        DateTime expirationDate,
        decimal paidFees,
        bool isActive,
        string? notes,
        string? issueReason) : base(id)
    {
        ApplicationId = applicationId;
        LicenseClassId = licenseClassId;
        IssueDate = issueDate;
        ExpirationDate = expirationDate;
        PaidFees = paidFees;
        IsActive = isActive;
        Notes = notes;
        IssueReason = issueReason;
    }

    public static Result<License> Create(
        Guid id,
        Guid applicationId,
        Guid licenseClassId,
        DateTime issueDate,
        DateTime expirationDate,
        decimal paidFees,
        bool isActive,
        string? notes,
        string? issueReason)
    {
        if (id == Guid.Empty)
            return LicenseErrors.IdRequired;

        if (licenseClassId == Guid.Empty)
            return LicenseErrors.LicenseClassIdRequired;

        if (applicationId == Guid.Empty)
            return LicenseErrors.AplicationIdRequired;

        if (issueDate > DateTime.Now)
            return LicenseErrors.IssueDateInvalid;

        if (expirationDate <= issueDate)
            return LicenseErrors.ExpirationDateInvalid;

        if (paidFees <= 0)
            return LicenseErrors.PaidFeesRequired;

        return new License(
        id,
        applicationId,
        licenseClassId,
        issueDate,
        expirationDate,
        paidFees,
        isActive,
        notes,
        issueReason);
    }

    public Result<Updated> Update(
        bool isActive,
        string? notes,
        string? issueReason)
    {
        if (string.IsNullOrWhiteSpace(notes))
            return LicenseErrors.NotesRequired;

        if (string.IsNullOrWhiteSpace(issueReason))
            return LicenseErrors.IssueReasonRequired;

        IsActive = isActive;
        Notes = notes;
        IssueReason = issueReason;

        return Result.Updated;
    }
}