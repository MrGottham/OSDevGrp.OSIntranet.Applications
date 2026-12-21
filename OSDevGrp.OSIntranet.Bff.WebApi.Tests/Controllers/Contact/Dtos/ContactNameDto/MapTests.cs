using AutoFixture;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData;
using OSDevGrp.OSIntranet.WebApi.ClientApi;
using Dto = OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos.ContactNameDto;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Contact.Dtos.ContactNameDto;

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
        ContactModel contact = _fixture.CreateContactModel();
        Dto result = Dto.Map(contact);

        Assert.That(result.ExternalIdentifier, Is.EqualTo(contact.ExternalIdentifier));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsDisplayName()
    {
        ContactModel contact = _fixture.CreateContactModel();
        Dto result = Dto.Map(contact);

        Assert.That(result.DisplayName, Is.EqualTo(contact.Name.DisplayName));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsGivenName()
    {
        ContactModel contact = _fixture.CreateContactModel();
        Dto result = Dto.Map(contact);

        Assert.That(result.GivenName, Is.EqualTo(contact.Name.GivenName));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsMiddleName()
    {
        ContactModel contact = _fixture.CreateContactModel();
        Dto result = Dto.Map(contact);

        Assert.That(result.MiddleName, Is.EqualTo(contact.Name.MiddleName));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsSurname()
    {
        ContactModel contact = _fixture.CreateContactModel();
        Dto result = Dto.Map(contact);

        Assert.That(result.Surname, Is.EqualTo(contact.Name.Surname));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsFullName()
    {
        ContactModel contact = _fixture.CreateContactModel();
        Dto result = Dto.Map(contact);

        Assert.That(result.FullName, Is.EqualTo(contact.Name.FullName));
    }
}