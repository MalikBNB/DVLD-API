using DVLD.Domain.Common;
using DVLD.Domain.Common.Results;
using DVLD.Domain.Models.Errors;

namespace DVLD.Domain.Models;

public sealed class Driver : AuditableEntity
{
    public string? DriverNo { get; private set; }

    public Guid ApplicantId { get; }
    public Applicant? Applicant { get; set; }

    private readonly List<License> _licenses = [];
    public IEnumerable<License> Licenses => _licenses.AsReadOnly();

    private Driver() { }

    private Driver(Guid id, string driverNo, List<License> licenses) : base(id)
    {
        DriverNo = driverNo;
        _licenses = licenses;
    }

    public static Result<Driver> Create(Guid id, string driverNo, List<License> licenses)
    {
        if (string.IsNullOrWhiteSpace(driverNo))
            return DriverErrors.DriverNoRequired;

        return new Driver(id, driverNo, licenses);
    }

    public Result<Updated> Update(string driverNo)
    {
        if (string.IsNullOrWhiteSpace(driverNo))
            return DriverErrors.DriverNoRequired;

        DriverNo = driverNo;
        return Result.Updated;
    }

    public Result<Updated> UpsertLicenses(List<License> incomingLicenses)
    {
        _licenses.RemoveAll(existing => incomingLicenses.All(il => il.Id != existing.Id));

        foreach (var incoming in incomingLicenses)
        {
            var existing = _licenses.FirstOrDefault(l => l.Id == incoming.Id);
            if (existing is null)
            {
                _licenses.Add(incoming);
            }
            else
            {
                var updateLicenseResult = incoming.Update(incoming.IsActive, incoming.Notes, incoming.IssueReason);
                if (updateLicenseResult.IsError)
                    return updateLicenseResult.Errors!;
            }
        }

        return Result.Updated;
    }

}
