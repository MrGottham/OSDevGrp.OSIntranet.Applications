using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos;
using OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos;
using System.ComponentModel.DataAnnotations;
using Dto = OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos.UpcomingBirthdayDto;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Contact.Dtos.UpcomingBirthdayDto;

[TestFixture]
public class ValidationTests
{
    [Test]
    [Category("UnitTest")]
    [TestCase(nameof(Dto.Birthday))]
    [TestCase(nameof(Dto.UpcomingBirthday))]
    public void Validate_WhenBirthdayIsNull_RejectsValue(string propertyName)
    {
        Dto dto = CreateDto();
        typeof(Dto).GetProperty(propertyName)!.SetValue(dto, null);
        List<ValidationResult> results = [];
        Validator.TryValidateObject(dto, new ValidationContext(dto), results, true);

        Assert.That(results.Any(result => result.MemberNames.Contains(propertyName)), Is.True);
    }

    [Test]
    [Category("UnitTest")]
    public void Validate_WhenBirthdaysAreSet_AcceptsValue()
    {
        Dto dto = CreateDto();
        List<ValidationResult> results = [];
        Validator.TryValidateObject(dto, new ValidationContext(dto), results, true);

        Assert.That(results, Is.Empty);
    }

    private static Dto CreateDto()
    {
        return new Dto
        {
            ExternalIdentifier = "id",
            DisplayName = "Name",
            Birthday = CreateBirthdayDto(),
            UpcomingBirthday = CreateBirthdayDto()
        };
    }

    private static BirthdayDto CreateBirthdayDto()
    {
        return new BirthdayDto
        {
            Birthday = new ValueDisplayerDto { Label = "Label", Value = "Value" },
            Age = new ValueDisplayerDto { Label = "Label", Value = "Value" }
        };
    }
}