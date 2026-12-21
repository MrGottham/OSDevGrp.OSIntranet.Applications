using AutoFixture;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData;
using OSDevGrp.OSIntranet.WebApi.ClientApi;
using Dto = OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos.ContactInfoDto;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Contact.Dtos.ContactInfoDto;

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
    public void Map_WhenCalled_MapsPrimaryPhone()
    {
        ContactModel contact = _fixture.CreateContactModel();
        Dto result = Dto.Map(contact);

        Assert.That(result.PrimaryPhone, Is.EqualTo(contact.PrimaryPhone));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsSecondaryPhone()
    {
        ContactModel contact = _fixture.CreateContactModel();
        Dto result = Dto.Map(contact);

        Assert.That(result.SecondaryPhone, Is.EqualTo(contact.SecondaryPhone));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsHomePhone()
    {
        ContactModel contact = _fixture.CreateContactModel();
        Dto result = Dto.Map(contact);

        Assert.That(result.HomePhone, Is.EqualTo(contact.HomePhone));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsMobilePhone()
    {
        ContactModel contact = _fixture.CreateContactModel();
        Dto result = Dto.Map(contact);

        Assert.That(result.MobilePhone, Is.EqualTo(contact.MobilePhone));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsMailAddress()
    {
        ContactModel contact = _fixture.CreateContactModel();
        Dto result = Dto.Map(contact);

        Assert.That(result.MailAddress, Is.EqualTo(contact.MailAddress));
    }
}