using DVLD.Domain.Common;
using DVLD.Domain.Common.Results;
using DVLD.Domain.Models.Errors;

namespace DVLD.Domain.Models;

public sealed class TestType : AuditableEntity
{
    public string? Title { get; private set; }
    public string? Description { get; private set; }
    public decimal PaidFees { get; private set; }

    private readonly List<TestAppointment> _testAppointments = [];
    public IEnumerable<TestAppointment> TestAppointments => _testAppointments.AsReadOnly();

    private TestType() { }

    public TestType(Guid id, string title, string description, decimal paidFees) : base(id)
    {
        Title = title;
        Description = description;
        PaidFees = paidFees;
    }

    public static Result<TestType> Create(Guid id, string title, string description, decimal paidFees)
    {
        if (string.IsNullOrWhiteSpace(title))
            return TestTypeErrors.TitleRequired;

        if (string.IsNullOrWhiteSpace(description))
            return TestTypeErrors.DescriptionRequired;

        if (paidFees <= 0)
            return TestTypeErrors.PaidFeesRequired;

        return new TestType(id, title, description, paidFees);
    }

    public Result<Updated> Update(string title, string description, decimal paidFees)
    {
        if (string.IsNullOrWhiteSpace(title))
            return TestTypeErrors.TitleRequired;

        if (string.IsNullOrWhiteSpace(description))
            return TestTypeErrors.DescriptionRequired;

        if (paidFees <= 0)
            return TestTypeErrors.PaidFeesRequired;

        Title = title;
        Description = description;
        PaidFees = paidFees;

        return Result.Updated;
    }
}