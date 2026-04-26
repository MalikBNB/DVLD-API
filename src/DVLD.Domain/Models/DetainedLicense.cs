using DVLD.Domain.Common;
using DVLD.Domain.Common.Results;
using DVLD.Domain.Models.Errors;

namespace DVLD.Domain.Models;

public sealed class DetainedLicense : AuditableEntity
{
    public decimal FineFees { get; private set; }
    public bool IsReleased { get; private set; }
    public DateTime? DetainDate { get; private set; }
    public DateTime? ReleaseDate { get; private set; }

    public Guid ApplicationId { get; }
    public Application? Application { get; set; }

    public Guid LicenseId { get; }
    public License? License { get; set; }

    private DetainedLicense() { }

    public DetainedLicense(
        Guid id,
        Guid applicationId,
        Guid licenseId,
        decimal fineFees,
        bool isReleased,
        DateTime detainDate,
        DateTime? releaseDate) : base(id)
    {
        ApplicationId = applicationId;
        LicenseId = licenseId;
        FineFees = fineFees;
        IsReleased = isReleased;
        DetainDate = detainDate;
        ReleaseDate = releaseDate;
    }

    public static Result<DetainedLicense> Create(
        Guid id,
        Guid applicationId,
        Guid licenseId,
        decimal fineFees,
        bool isReleased,
        DateTime detainDate,
        DateTime? releaseDate)
    {
        if (id == Guid.Empty)
            return DetainedLicenseErrors.IdRequired;

        if (licenseId == Guid.Empty)
            return DetainedLicenseErrors.LicenseIdRequired;

        if (applicationId == Guid.Empty)
            return DetainedLicenseErrors.AplicationIdRequired;

        if (fineFees <= 0)
            return DetainedLicenseErrors.FineFeesRequired;

        if (detainDate > DateTime.Now)
            return DetainedLicenseErrors.DetainDateInvalid;

        if (releaseDate is not null && releaseDate <= detainDate)
            return DetainedLicenseErrors.ReleaseDateInvalid;

        return new DetainedLicense(
        id,
        applicationId,
        licenseId,
        fineFees,
        isReleased,
        detainDate,
        releaseDate);
    }

    public Result<Updated> Update(decimal fineFees, DateTime detainDate)
    {
        if (IsReleased)
            return DetainedLicenseErrors.Readonly;

        if (fineFees <= 0)
            return DetainedLicenseErrors.FineFeesRequired;

        if (detainDate > DateTime.Now)
            return DetainedLicenseErrors.DetainDateInvalid;

        FineFees = fineFees;
        DetainDate = detainDate;

        return Result.Updated;
    }

    public Result<Updated> ReleaseLicense(bool isReleased, DateTime releaseDate)
    {
        if (IsReleased)
            return DetainedLicenseErrors.Readonly;

        if (releaseDate <= DetainDate)
            return DetainedLicenseErrors.ReleaseDateInvalid;

        IsReleased = isReleased;
        ReleaseDate = releaseDate;

        return Result.Updated;
    }
}