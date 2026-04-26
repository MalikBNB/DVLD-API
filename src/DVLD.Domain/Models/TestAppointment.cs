using DVLD.Domain.Common;
using DVLD.Domain.Common.Results;
using DVLD.Domain.Models.Errors;

namespace DVLD.Domain.Models;

public sealed class TestAppointment : AuditableEntity
{
    public DateTime AppointmentDate { get; private set; }
    public decimal PaidFees { get; private set; }
    public bool IsLocked { get; private set; }

    public Guid TestTypeId { get; }
    public TestType? TestType { get; set; }

    public Guid LocalLicenseApplicationId { get; }
    public LocalLicenseApplication? LocalLicenseApplication { get; set; }

    private TestAppointment() { }

    public TestAppointment(
        Guid id,
        Guid localLicenseApplicationId,
        Guid testTypeId,
        DateTime appointmentDate,
        decimal paidFees,
        bool isLocked) : base(id)
    {
        LocalLicenseApplicationId = localLicenseApplicationId;
        TestTypeId = testTypeId;
        AppointmentDate = appointmentDate;
        PaidFees = paidFees;
        IsLocked = isLocked;
    }

    public static Result<TestAppointment> Create(
        Guid id,
        Guid localLicenseApplicationId,
        Guid testTypeId,
        DateTime appointmentDate,
        decimal paidFees,
        bool isLocked)
    {
        if (localLicenseApplicationId == Guid.Empty)
            return TestAppointmentErrors.LocalLicenseApplicationIdRequired;

        if (testTypeId == Guid.Empty)
            return TestAppointmentErrors.TestTypeIdRequired;

        if (appointmentDate < DateTime.Now)
            return TestAppointmentErrors.TestAppointmentDateInvalid;

        if (paidFees <= 0)
            return TestAppointmentErrors.PaidFeesRequired;

        return new TestAppointment(
            id,
            localLicenseApplicationId,
            testTypeId,
            appointmentDate,
            paidFees,
            isLocked);
    }

    public Result<Updated> Update(DateTime appointmentDate, decimal paidFees, bool isLocked)
    {
        if (IsLocked)
            return TestAppointmentErrors.Readonly;

        if (appointmentDate < DateTime.Now)
            return TestAppointmentErrors.TestAppointmentDateInvalid;

        if (paidFees <= 0)
            return TestAppointmentErrors.PaidFeesRequired;

        AppointmentDate = appointmentDate;
        PaidFees = paidFees;
        IsLocked = isLocked;

        return Result.Updated;
    }
}