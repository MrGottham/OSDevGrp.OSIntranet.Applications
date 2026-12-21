using NUnit.Framework;
using System.ComponentModel.DataAnnotations;
using Dto = OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos.ContactInfoDto;
using NameDto = OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos.ContactNameDto;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Contact.Dtos.ContactInfoDto;

[TestFixture]
public class ValidationTests
{
    [Test]
    [Category("UnitTest")]
    [TestCase("+45 12345678", true)]
    [TestCase("invalid", false)]
    [TestCase(null, true)]
    public void Validate_WhenPhoneVaries_EnforcesPattern(string? phone, bool valid)
    {
        Dto dto = new Dto { ExternalIdentifier = "id", DisplayName = "Name", MobilePhone = phone };
        List<ValidationResult> results = [];
        Validator.TryValidateObject(dto, new ValidationContext(dto), results, true);

        Assert.That(results.All(result => !result.MemberNames.Contains(nameof(Dto.MobilePhone))), Is.EqualTo(valid));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase("person@example.com", true)]
    [TestCase("invalid", false)]
    [TestCase(null, true)]
    public void Validate_WhenMailVaries_EnforcesPattern(string? mail, bool valid)
    {
        Dto dto = new Dto { ExternalIdentifier = "id", DisplayName = "Name", MailAddress = mail };
        List<ValidationResult> results = [];
        Validator.TryValidateObject(dto, new ValidationContext(dto), results, true);

        Assert.That(results.All(result => !result.MemberNames.Contains(nameof(Dto.MailAddress))), Is.EqualTo(valid));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(nameof(NameDto.DisplayName))]
    [TestCase(nameof(NameDto.GivenName))]
    [TestCase(nameof(NameDto.MiddleName))]
    [TestCase(nameof(NameDto.Surname))]
    [TestCase(nameof(NameDto.FullName))]
    [TestCase(nameof(Dto.MailAddress))]
    public void Validate_WhenNameOrMailExceeds256_RejectsValue(string propertyName)
    {
        Dto dto = new Dto { ExternalIdentifier = "id", DisplayName = "Name" };
        typeof(Dto).GetProperty(propertyName)!.SetValue(dto, new string('a', 257));
        List<ValidationResult> results = [];
        Validator.TryValidateObject(dto, new ValidationContext(dto), results, true);

        Assert.That(results.Any(result => result.MemberNames.Contains(propertyName)), Is.True);
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(nameof(Dto.PrimaryPhone))]
    [TestCase(nameof(Dto.SecondaryPhone))]
    [TestCase(nameof(Dto.HomePhone))]
    [TestCase(nameof(Dto.MobilePhone))]
    public void Validate_WhenPhoneExceeds32_RejectsValue(string propertyName)
    {
        Dto dto = new Dto { ExternalIdentifier = "id", DisplayName = "Name" };
        typeof(Dto).GetProperty(propertyName)!.SetValue(dto, new string('1', 33));
        List<ValidationResult> results = [];
        Validator.TryValidateObject(dto, new ValidationContext(dto), results, true);

        Assert.That(results.Any(result => result.MemberNames.Contains(propertyName)), Is.True);
    }
}