using DVLD.Domain.Common;
using DVLD.Domain.Common.Results;
using DVLD.Domain.Models.Errors;

namespace DVLD.Domain.Models;

public sealed class Test : AuditableEntity
{
    public string? TestResult { get; private set; }
    public string? Notes { get; private set; }

    public Guid AppointmentId { get; }
    public TestAppointment? Appointment { get; set; }

    private Test() { }

    public Test(Guid id, Guid appointmentId, string result, string notes) : base(id)
    {
        AppointmentId = appointmentId;
        TestResult = result;
        Notes = notes;
    }

    public static Result<Test> Create(Guid id, Guid appointmentId, string result, string notes)
    {
        if (appointmentId == Guid.Empty)
            return TestErrors.AppointmentIdRequired;

        if (string.IsNullOrWhiteSpace(result))
            return TestErrors.ResultRequired;

        return new Test(id, appointmentId, result, notes);
    }

    public Result<Updated> AddNotes(string notes)
    {
        if (string.IsNullOrWhiteSpace(notes))
            return TestErrors.NotesRequired;

        Notes = notes;

        return Result.Updated;
    }
}