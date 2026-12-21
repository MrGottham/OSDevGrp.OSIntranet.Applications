using AutoFixture;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contacts;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData;
using OSDevGrp.OSIntranet.WebApi.ClientApi;
using System.Text.Json;
using Dto = OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos.ContactsResponseDto;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Contact.Dtos.ContactsResponseDto;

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
    public void Map_WhenContactHasBirthdays_ListJsonContainsNoBirthday()
    {
        ContactsResponse response = new ContactsResponse([_fixture.CreateContactModel(new BirthdayModel(42, new DateOnly(1984, 5, 1)), new BirthdayModel(43, new DateOnly(2027, 5, 1)))], new Dictionary<StaticTextKey, string>());
        Dto result = Dto.Map(response);
        using JsonDocument document = JsonDocument.Parse(JsonSerializer.Serialize(result, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
        JsonElement contact = document.RootElement.GetProperty("contacts")[0];

        Assert.That(contact.EnumerateObject().Select(property => property.Name), Does.Not.Contain("birthday"));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenContactHasBirthdays_ListJsonContainsNoUpcomingBirthday()
    {
        ContactsResponse response = new ContactsResponse([_fixture.CreateContactModel(new BirthdayModel(42, new DateOnly(1984, 5, 1)), new BirthdayModel(43, new DateOnly(2027, 5, 1)))], new Dictionary<StaticTextKey, string>());
        Dto result = Dto.Map(response);
        using JsonDocument document = JsonDocument.Parse(JsonSerializer.Serialize(result, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
        JsonElement contact = document.RootElement.GetProperty("contacts")[0];

        Assert.That(contact.EnumerateObject().Select(property => property.Name), Does.Not.Contain("upcomingBirthday"));
    }
}