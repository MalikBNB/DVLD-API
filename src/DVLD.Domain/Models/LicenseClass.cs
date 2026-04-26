using DVLD.Domain.Common;
using DVLD.Domain.Common.Results;
using DVLD.Domain.Models.Errors;

namespace DVLD.Domain.Models;

public sealed class LicenseClass : AuditableEntity
{
    public string? Name { get; private set; }
    public string? Description { get; private set; }
    public short MinimumAllowedAge { get; private set; }
    public short DefaultValidityLength { get; private set; }
    public decimal Fees { get; private set; }

    private readonly List<License> _licenses = [];
    public IEnumerable<License> Licenses => _licenses.AsReadOnly();

    private readonly List<LocalLicenseApplication> _localLicenseApplications = [];
    public IEnumerable<LocalLicenseApplication> LocalLicenseApplications => _localLicenseApplications.AsReadOnly();

    private LicenseClass() { }

    public LicenseClass(
        Guid id,
        string name,
        string description,
        short minimumAllowedAge,
        short defaultValidityLength,
        decimal fees) : base(id)
    {
        Name = name;
        Description = description;
        MinimumAllowedAge = minimumAllowedAge;
        DefaultValidityLength = defaultValidityLength;
        Fees = fees;
    }

    public static Result<LicenseClass> Create(
        Guid id,
        string name,
        string description,
        short minimumAllowedAge,
        short defaultValidityLength,
        decimal fees)
    {
        if (string.IsNullOrWhiteSpace(name))
            return LicenseClassErrors.NameRequired;

        if (string.IsNullOrWhiteSpace(description))
            return LicenseClassErrors.DescriptionRequired;

        if (minimumAllowedAge < 18)
            return LicenseClassErrors.MinimumAllowedAgeInvalid;

        if (defaultValidityLength < 5 || defaultValidityLength > 10)
            return LicenseClassErrors.DefaultValidityLengthInvalid;

        if (fees <= 0)
            return LicenseClassErrors.FeesRequired;

        return new LicenseClass(
            id,
            name,
            description,
            minimumAllowedAge,
            defaultValidityLength,
            fees);
    }

    public Result<Updated> Update(
        string name,
        string description,
        short minimumAllowedAge,
        short defaultValidityLength,
        decimal fees)
    {
        if (string.IsNullOrWhiteSpace(name))
            return LicenseClassErrors.NameRequired;

        if (string.IsNullOrWhiteSpace(description))
            return LicenseClassErrors.DescriptionRequired;

        if (minimumAllowedAge < 18)
            return LicenseClassErrors.MinimumAllowedAgeInvalid;

        if (defaultValidityLength < 5 || defaultValidityLength > 10)
            return LicenseClassErrors.DefaultValidityLengthInvalid;

        if (fees <= 0)
            return LicenseClassErrors.FeesRequired;

        Name = name;
        Description = description;
        MinimumAllowedAge = minimumAllowedAge;
        DefaultValidityLength = defaultValidityLength;
        Fees = fees;

        return Result.Updated;
    }
}