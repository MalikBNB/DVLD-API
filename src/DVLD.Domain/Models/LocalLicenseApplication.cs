using DVLD.Domain.Common;
using DVLD.Domain.Common.Results;
using DVLD.Domain.Models.Errors;

namespace DVLD.Domain.Models;

public sealed class LocalLicenseApplication : AuditableEntity
{
    public Guid ApplicationId { get; }
    public Application? Application { get; set; }

    public Guid LicenseClassId { get; }
    public LicenseClass? LicenseClass { get; set; }

    private readonly List<TestAppointment> _testAppointments = [];
    public IEnumerable<TestAppointment> TestAppointments => _testAppointments.AsReadOnly();

    private LocalLicenseApplication() { }

    public LocalLicenseApplication(Guid id, Guid licenseClassId, Guid applicationId) : base(id)
    {
        LicenseClassId = licenseClassId;
        ApplicationId = applicationId;
    }

    public static Result<LocalLicenseApplication> Create(Guid id, Guid licenseClassId, Guid applicationId)
    {
        if (licenseClassId == Guid.Empty)
            return LocalLicenseApplicationErrors.LicenseClassIdRequired;

        if (applicationId == Guid.Empty)
            return LocalLicenseApplicationErrors.AplicationIdRequired;

        return new LocalLicenseApplication(id, licenseClassId, applicationId);
    }
}