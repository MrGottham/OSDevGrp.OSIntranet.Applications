using AutoFixture;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contact;
using Dto = OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos.ContactDto;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Contact.Dtos.ContactDto;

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
    public void Map_WhenCalled_MapsBirthdayAge()
    {
        ContactResponse response = _fixture.CreateContactResponse();
        Dto result = Dto.Map(response.Contact, response.DynamicTexts);

        Assert.That(result.Birthday!.Age.Value, Is.EqualTo("42 år"));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsUpcomingBirthdayAge()
    {
        ContactResponse response = _fixture.CreateContactResponse();
        Dto result = Dto.Map(response.Contact, response.DynamicTexts);

        Assert.That(result.UpcomingBirthday!.Age.Value, Is.EqualTo("43 år"));
    }
}