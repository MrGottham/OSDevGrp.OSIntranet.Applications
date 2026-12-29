using AutoFixture;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contact;
using System.Text.Json;
using Dto = OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos.ContactResponseDto;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Contact.Dtos.ContactResponseDto;

[TestFixture]
public class MapTests
{
    private Fixture _fixture = null!;

    [SetUp]
    public void SetUp()
    {
        _fixture = new Fixture();
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(true, true)]
    [TestCase(true, false)]
    [TestCase(false, true)]
    [TestCase(false, false)]
    public void Map_WhenBirthdayModelsVary_MapsBirthdayIndependently(bool hasBirthday, bool hasUpcomingBirthday)
    {
        Dto result = Dto.Map(_fixture.CreateContactResponse(hasBirthday, hasUpcomingBirthday));

        Assert.That(result.Birthday != null, Is.EqualTo(hasBirthday));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(true, true)]
    [TestCase(true, false)]
    [TestCase(false, true)]
    [TestCase(false, false)]
    public void Map_WhenBirthdayModelsVary_MapsUpcomingBirthdayIndependently(bool hasBirthday, bool hasUpcomingBirthday)
    {
        Dto result = Dto.Map(_fixture.CreateContactResponse(hasBirthday, hasUpcomingBirthday));

        Assert.That(result.UpcomingBirthday != null, Is.EqualTo(hasUpcomingBirthday));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenBothBirthdaysExist_MapsBirthdayDisplayer()
    {
        Dto result = Dto.Map(_fixture.CreateContactResponse());

        Assert.That(result.Birthday!.Birthday.Value, Is.EqualTo("birth date"));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenBothBirthdaysExist_MapsAgeDisplayer()
    {
        Dto result = Dto.Map(_fixture.CreateContactResponse());

        Assert.That(result.Birthday!.Age.Value, Is.EqualTo("42 år"));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenBothBirthdaysExist_MapsUpcomingBirthdayDisplayer()
    {
        Dto result = Dto.Map(_fixture.CreateContactResponse());

        Assert.That(result.UpcomingBirthday!.Birthday.Value, Is.EqualTo("next date"));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenBothBirthdaysExist_MapsUpcomingAgeDisplayer()
    {
        Dto result = Dto.Map(_fixture.CreateContactResponse());

        Assert.That(result.UpcomingBirthday!.Age.Value, Is.EqualTo("43 år"));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenBothBirthdaysAreMissing_RetainsBirthdayLabels()
    {
        Dto result = Dto.Map(_fixture.CreateContactResponse(false, false));

        Assert.That(result.StaticTexts.Select(text => text.Key), Is.EquivalentTo(new[] { "DateOfBirth", "Age", "UpcomingBirthday" }));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenSerialized_ContainsFlatContactFields()
    {
        Dto result = Dto.Map(_fixture.CreateContactResponse());
        using JsonDocument document = JsonDocument.Parse(JsonSerializer.Serialize(result, new JsonSerializerOptions(JsonSerializerDefaults.Web)));

        Assert.That(document.RootElement.EnumerateObject().Select(property => property.Name), Does.Contain("externalIdentifier"));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenSerialized_DoesNotContainNestedContact()
    {
        Dto result = Dto.Map(_fixture.CreateContactResponse());
        using JsonDocument document = JsonDocument.Parse(JsonSerializer.Serialize(result, new JsonSerializerOptions(JsonSerializerDefaults.Web)));

        Assert.That(document.RootElement.EnumerateObject().Select(property => property.Name), Does.Not.Contain("contact"));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenBirthdayDisplayerIsMissing_Throws()
    {
        ContactResponse valid = _fixture.CreateContactResponse();
        ContactResponse response = new ContactResponse(valid.Contact, new Moq.Mock<OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText.IContactTexts>().Object, valid.StaticTexts);

        Assert.That(() => Dto.Map(response), Throws.InvalidOperationException);
    }
}