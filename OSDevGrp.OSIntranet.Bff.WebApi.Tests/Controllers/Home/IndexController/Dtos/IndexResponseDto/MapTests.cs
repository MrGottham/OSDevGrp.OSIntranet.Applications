using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Home.Index;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.UserInfo;
using OSDevGrp.OSIntranet.Bff.WebApi.Tests.Shared.Dtos;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Home.IndexController.Dtos.IndexResponseDto;

[TestFixture]
public class MapTests
{
    #region Private variables

    private Fixture? _fixture;
    private Random? _random;

    #endregion

    [SetUp]
    public void SetUp()
    {
        _fixture = new Fixture();
        _random = new Random(_fixture.Create<int>());
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenUserInfoHasContactsAccess_ReturnsUserInfoDtoWithHasContactsAccessTrue()
    {
        IndexResponse indexResponse = CreateIndexResponse(_fixture!.CreateUserInfoModel(_random!, hasContactsAccess: true));

        global::OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Home.Dtos.IndexResponseDto result = global::OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Home.Dtos.IndexResponseDto.Map(indexResponse);

        Assert.That(result.UserInfo!.HasContactsAccess, Is.True);
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenUserInfoHasExternalContactsAccess_ReturnsUserInfoDtoWithHasExternalContactsAccessTrue()
    {
        IndexResponse indexResponse = CreateIndexResponse(_fixture!.CreateUserInfoModel(_random!, hasExternalContactsAccess: true));

        global::OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Home.Dtos.IndexResponseDto result = global::OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Home.Dtos.IndexResponseDto.Map(indexResponse);

        Assert.That(result.UserInfo!.HasExternalContactsAccess, Is.True);
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenUserInfoHasNoExternalContactsAccess_ReturnsUserInfoDtoWithHasExternalContactsAccessFalse()
    {
        IndexResponse indexResponse = CreateIndexResponse(_fixture!.CreateUserInfoModel(_random!, hasExternalContactsAccess: false));

        global::OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Home.Dtos.IndexResponseDto result = global::OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Home.Dtos.IndexResponseDto.Map(indexResponse);

        Assert.That(result.UserInfo!.HasExternalContactsAccess, Is.False);
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenUserInfoHasDefaultCountryCode_ReturnsUserInfoDtoWithSameDefaultCountryCode()
    {
        Mock<IUserInfoModel> userInfoModelMock = _fixture!.CreateUserInfoModelMock(_random!);
        userInfoModelMock.Setup(m => m.DefaultCountryCode)
            .Returns("DK");
        IndexResponse indexResponse = CreateIndexResponse(userInfoModelMock.Object);

        global::OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Home.Dtos.IndexResponseDto result = global::OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Home.Dtos.IndexResponseDto.Map(indexResponse);

        Assert.That(result.UserInfo!.DefaultCountryCode, Is.EqualTo("DK"));
    }

    private IndexResponse CreateIndexResponse(IUserInfoModel userInfoModel)
    {
        IReadOnlyDictionary<StaticTextKey, string> staticTexts = _fixture!.CreateStaticTexts(_random!);
        StaticTextKey titleSelector = staticTexts.First().Key;

        return new IndexResponse(titleSelector, userInfoModel, staticTexts);
    }
}