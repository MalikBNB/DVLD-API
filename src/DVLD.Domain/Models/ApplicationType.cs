using DVLD.Domain.Common;
using DVLD.Domain.Common.Results;
using DVLD.Domain.Models.Errors;

namespace DVLD.Domain.Models;

public sealed class ApplicationType : AuditableEntity
{
    public string? Title { get; private set; }
    public decimal? Fees { get; private set; }

    private readonly List<Application> _applications = [];
    public IEnumerable<Application> Applications => _applications.AsReadOnly();

    private ApplicationType() { }

    public ApplicationType(Guid id, string title, decimal fees) : base(id)
    {
        Title = title;
        Fees = fees;
    }

    public static Result<ApplicationType> Create(Guid id, string title, decimal fees)
    {
        if (id == Guid.Empty)
            return ApplicationTypeErrors.IdRequired;
        if (string.IsNullOrWhiteSpace(title))
            return ApplicationTypeErrors.TitleRequired;
        if (fees <= 0)
            return ApplicationTypeErrors.InvalidFees;

        return new ApplicationType(id, title, fees);
    }

    public Result<Updated> Update(string title, decimal fees)
    {
        if (string.IsNullOrWhiteSpace(title))
            return ApplicationTypeErrors.TitleRequired;
        if (fees <= 0)
            return ApplicationTypeErrors.InvalidFees;

        Title = title;
        Fees = fees;

        return Result.Updated;
    }
}