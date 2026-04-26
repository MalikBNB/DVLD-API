using System.Net.Mail;
using System.Text.RegularExpressions;
using DVLD.Domain.Common;
using DVLD.Domain.Common.Results;
using DVLD.Domain.Models.Errors;

namespace DVLD.Domain.Models;

public sealed class Applicant : AuditableEntity
{
    public string? NationalNo { get; private set; }
    public string? FirstName { get; private set; }
    public string? LastName { get; private set; }
    public DateTime? DateOfBirth { get; private set; }
    public string? Gendor { get; private set; }
    public string? Address { get; private set; }
    public string? Phone { get; private set; }
    public string? Email { get; private set; }
    public string? ImageUrl { get; private set; }

    public Guid CountryId { get; }
    public Country? Country { get; set; }

    private readonly List<Application> _applications = [];
    public IEnumerable<Application> Applications => _applications.AsReadOnly();

    private Applicant() { }

    private Applicant(
        Guid id,
        string nationalNo,
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        string gendor,
        string phone,
        string email,
        string imageUrl,
        List<Application> applications) : base(id)
    {
        NationalNo = nationalNo.Trim();
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        DateOfBirth = dateOfBirth;
        Gendor = gendor.Trim();
        Phone = phone.Trim();
        Email = email.Trim();
        ImageUrl = imageUrl.Trim();
        _applications = applications;
    }

    public static Result<Applicant> Create(
        Guid id,
        string nationalNo,
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        string gendor,
        string phone,
        string email,
        string imageUrl,
        List<Application> applications)
    {
        if (string.IsNullOrWhiteSpace(nationalNo))
            return ApplicantErrors.NationalNoRequired;

        if (string.IsNullOrWhiteSpace(firstName))
            return ApplicantErrors.FirstNameRequired;

        if (string.IsNullOrWhiteSpace(lastName))
            return ApplicantErrors.LastNameRequired;

        var dateOfBirthResult = BirthDate.Validate(dateOfBirth);
        if (dateOfBirthResult.IsError)
            return dateOfBirthResult.Errors!;

        var validGenders = new[] { "M", "F" };
        if (string.IsNullOrWhiteSpace(gendor) || !validGenders.Contains(gendor, StringComparer.OrdinalIgnoreCase))
            return ApplicantErrors.GendorInvalid;

        if (string.IsNullOrWhiteSpace(phone) || !Regex.IsMatch(phone, @"^\+?\d{7,15}$"))
            return ApplicantErrors.PhoneInvalid;

        if (string.IsNullOrWhiteSpace(imageUrl))
            return ApplicantErrors.ImageUrlRequired;

        if (string.IsNullOrWhiteSpace(email))
            return ApplicantErrors.EmailRequired;

        try
        {
            _ = new MailAddress(email);
        }
        catch
        {
            return ApplicantErrors.EmailInvalid;
        }

        return new Applicant(
            id,
            nationalNo,
            firstName,
            lastName,
            dateOfBirth,
            gendor,
            phone,
            email,
            imageUrl,
            applications);
    }

    public Result<Updated> Update(
        string nationalNo,
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        string gendor,
        string phone,
        string email,
        string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(nationalNo))
            return ApplicantErrors.NationalNoRequired;

        if (string.IsNullOrWhiteSpace(firstName))
            return ApplicantErrors.FirstNameRequired;

        if (string.IsNullOrWhiteSpace(lastName))
            return ApplicantErrors.LastNameRequired;

        var validGenders = new[] { "M", "F" };
        if (string.IsNullOrWhiteSpace(gendor) || !validGenders.Contains(gendor, StringComparer.OrdinalIgnoreCase))
            return ApplicantErrors.GendorInvalid;

        if (string.IsNullOrWhiteSpace(phone) || !Regex.IsMatch(phone, @"^\+?\d{7,15}$"))
            return ApplicantErrors.PhoneInvalid;

        if (string.IsNullOrWhiteSpace(imageUrl))
            return ApplicantErrors.ImageUrlRequired;

        if (string.IsNullOrWhiteSpace(email))
            return ApplicantErrors.EmailRequired;

        try
        {
            _ = new MailAddress(email);
        }
        catch
        {
            return ApplicantErrors.EmailInvalid;
        }

        var dateOfBirthResult = BirthDate.Validate(dateOfBirth);
        if (dateOfBirthResult.IsError)
            return dateOfBirthResult.Errors!;

        NationalNo = nationalNo.Trim();
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        DateOfBirth = dateOfBirth;
        Gendor = gendor.Trim();
        Phone = phone.Trim();
        Email = email.Trim();
        ImageUrl = imageUrl.Trim();

        return Result.Updated;
    }

    public Result<Updated> UpsertApplications(List<Application> incomingApplications)
    {
        _applications.RemoveAll(existing => incomingApplications.All(ia => ia.Id != existing.Id));

        foreach (var incoming in incomingApplications)
        {
            var existing = _applications.FirstOrDefault(a => a.Id == incoming.Id);
            if (existing is null)
            {
                _applications.Add(incoming);
            }
            else
            {
                var updateApplicationResult = existing.UpdateStatus(incoming.Status);
                if (updateApplicationResult.IsError)
                    return updateApplicationResult.Errors!;
            }
        }

        return Result.Updated;
    }
}

public sealed class BirthDate
{
    public DateTime Value { get; }

    public static Result<Success> Validate(DateTime value)
    {
        var today = DateTime.UtcNow.Date;

        if (value >= today)
            return ApplicantErrors.DateOfBirthInvalid;

        var age = today.Year - value.Year;
        if (value.Date > today.AddYears(-age))
            age--;

        if (age < 18)
            return ApplicantErrors.DateOfBirthInvalid;

        return Result.Success;
    }
}