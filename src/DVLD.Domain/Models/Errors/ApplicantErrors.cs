using DVLD.Domain.Common.Results;

namespace DVLD.Domain.Models.Errors;

public static class ApplicantErrors
{
    public static Error NationalNoRequired
        => Error.Validation(
            code: "Applicant.NationalNo.Required",
            description: "National number is required.");
    public static Error FirstNameRequired
        => Error.Validation(
            code: "Applicant.FirstName.Required",
            description: "First name is required.");
    public static Error LastNameRequired
        => Error.Validation(
            code: "Applicant.LastName.Required",
            description: "Last name is required.");
    public static Error DateOfBirthRequired
        => Error.Validation(
            code: "Applicant.DateOfBirth.Required",
            description: "Date of birth is required.");
    public static Error DateOfBirthInvalid
        => Error.Validation(
            code: "Applicant.DateOfBirth.Invalid",
            description: "Date of birth is invalid.");
    public static Error GendorInvalid
        => Error.Validation(
            code: "Applicant.Gendor.Invalid",
            description: "Gendor is invalid.");
    public static Error AddressRequired
        => Error.Validation(
            code: "Applicant.Address.Required",
            description: "Address is required.");
    public static Error EmailRequired
        => Error.Validation(
            code: "Applicant.Email.Required",
            description: "Email is required.");
    public static Error EmailInvalid
        => Error.Validation(
            code: "Applicant.Email.Invalid",
            description: "Email is invalid.");
    public static Error PhoneInvalid
        => Error.Validation(
            code: "Applicant.Phone.Invalid",
            description: "Phone is invalid.");
    public static Error ImageUrlRequired
        => Error.Validation(
            code: "Applicant.ImageUrl.Required",
            description: "Image url is required.");
}