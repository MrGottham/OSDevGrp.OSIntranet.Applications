using AutoFixture;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.UpcomingBirthdays;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.WebApi.Tests.Shared.Dtos;
using Dto = OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos.UpcomingBirthdaysResponseDto;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Contact.Dtos.UpcomingBirthdaysResponseDto;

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
    public void Map_WhenCalled_ReturnsAllUpcomingBirthdays()
    {
        UpcomingBirthdaysResponse response = new UpcomingBirthdaysResponse(
            [_fixture.CreateUpcomingBirthdayEntry(), _fixture.CreateUpcomingBirthdayEntry()],
            new Dictionary<StaticTextKey, string>());

        Dto result = Dto.Map(response);

        Assert.That(result.UpcomingBirthdays.Select(item => item.ExternalIdentifier), Is.EqualTo(response.UpcomingBirthdays.Select(entry => entry.Contact.ExternalIdentifier)));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenCalled_MapsStaticTexts()
    {
        IReadOnlyDictionary<StaticTextKey, string> staticTexts = _fixture.CreateStaticTexts(new Random(_fixture.Create<int>()));
        UpcomingBirthdaysResponse response = new UpcomingBirthdaysResponse([], staticTexts);

        Dto result = Dto.Map(response);

        Assert.That(result.StaticTexts.Select(item => item.Key), Is.EquivalentTo(staticTexts.Keys.Select(key => key.ToString())));
    }
}