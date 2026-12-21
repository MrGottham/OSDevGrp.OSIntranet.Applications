using NUnit.Framework;
using System.ComponentModel.DataAnnotations;
using Dto = OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos.ContactNameDto;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Contact.Dtos.ContactNameDto;

[TestFixture]
public class ValidationTests
{
    [Test]
    [Category("UnitTest")]
    [TestCase("", false)]
    [TestCase("x", true)]
    [TestCase(null, false)]
    public void Validate_WhenIdentifierVaries_EnforcesRequiredValue(string? identifier, bool valid)
    {
        Dto dto = new Dto { ExternalIdentifier = identifier!, DisplayName = "Name" };
        List<ValidationResult> results = [];
        Validator.TryValidateObject(dto, new ValidationContext(dto), results, true);

        Assert.That(results.All(result => !result.MemberNames.Contains(nameof(Dto.ExternalIdentifier))), Is.EqualTo(valid));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(256, true)]
    [TestCase(257, false)]
    public void Validate_WhenIdentifierLengthVaries_EnforcesMaximum(int length, bool valid)
    {
        Dto dto = new Dto { ExternalIdentifier = new string('x', length), DisplayName = "Name" };
        List<ValidationResult> results = [];
        Validator.TryValidateObject(dto, new ValidationContext(dto), results, true);

        Assert.That(results.All(result => !result.MemberNames.Contains(nameof(Dto.ExternalIdentifier))), Is.EqualTo(valid));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase("")]
    [TestCase(null)]
    public void Validate_WhenDisplayNameIsMissing_RejectsValue(string? displayName)
    {
        Dto dto = new Dto { ExternalIdentifier = "id", DisplayName = displayName! };
        List<ValidationResult> results = [];
        Validator.TryValidateObject(dto, new ValidationContext(dto), results, true);

        Assert.That(results.Any(result => result.MemberNames.Contains(nameof(Dto.DisplayName))), Is.True);
    }
}