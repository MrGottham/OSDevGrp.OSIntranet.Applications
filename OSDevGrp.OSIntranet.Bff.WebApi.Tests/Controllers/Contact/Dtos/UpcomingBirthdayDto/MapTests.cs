using AutoFixture;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.UpcomingBirthdays;
using Dto = OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos.UpcomingBirthdayDto;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Contact.Dtos.UpcomingBirthdayDto;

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
    public void Map_WhenCalled_MapsExternalIdentifier()
    {
        UpcomingBirthdayEntry entry = _fixture.CreateUpcomingBirthdayEntry();

        Dto result = Dto.Map(entry);

        Assert.That(result.ExternalIdentifier, Is.EqualTo(entry.Contact.ExternalIdentifier));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsDisplayName()
    {
        UpcomingBirthdayEntry entry = _fixture.CreateUpcomingBirthdayEntry();

        Dto result = Dto.Map(entry);

        Assert.That(result.DisplayName, Is.EqualTo(entry.Contact.Name.DisplayName));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsMailAddress()
    {
        UpcomingBirthdayEntry entry = _fixture.CreateUpcomingBirthdayEntry();

        Dto result = Dto.Map(entry);

        Assert.That(result.MailAddress, Is.EqualTo(entry.Contact.MailAddress));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsBirthdayValue()
    {
        UpcomingBirthdayEntry entry = _fixture.CreateUpcomingBirthdayEntry();

        Dto result = Dto.Map(entry);

        Assert.That(result.Birthday.Birthday.Value, Is.EqualTo("birth date"));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsBirthdayAge()
    {
        UpcomingBirthdayEntry entry = _fixture.CreateUpcomingBirthdayEntry(age: 42, upcomingAge: 43);

        Dto result = Dto.Map(entry);

        Assert.That(result.Birthday.Age.Value, Is.EqualTo("42 år"));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsUpcomingBirthdayValue()
    {
        UpcomingBirthdayEntry entry = _fixture.CreateUpcomingBirthdayEntry();

        Dto result = Dto.Map(entry);

        Assert.That(result.UpcomingBirthday.Birthday.Value, Is.EqualTo("next date"));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsUpcomingBirthdayAge()
    {
        UpcomingBirthdayEntry entry = _fixture.CreateUpcomingBirthdayEntry(age: 42, upcomingAge: 43);

        Dto result = Dto.Map(entry);

        Assert.That(result.UpcomingBirthday.Age.Value, Is.EqualTo("43 år"));
    }
}