using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Security.UserInfo;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.UserInfo;
using OSDevGrp.OSIntranet.Bff.WebApi.Tests.Shared.Dtos;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Security.SecurityController.Dtos.UserInfoResponseDto;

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
    public void Map_WhenUserInfoHasContactsAccess_ReturnsDtoWithHasContactsAccessTrue()
    {
        UserInfoResponse userInfoResponse = CreateUserInfoResponse(_fixture!.CreateUserInfoModel(_random!, hasContactsAccess: true));

        global::OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Security.Dtos.UserInfoResponseDto result = global::OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Security.Dtos.UserInfoResponseDto.Map(userInfoResponse);

        Assert.That(result.HasContactsAccess, Is.True);
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenUserInfoHasExternalContactsAccess_ReturnsDtoWithHasExternalContactsAccessTrue()
    {
        UserInfoResponse userInfoResponse = CreateUserInfoResponse(_fixture!.CreateUserInfoModel(_random!, hasExternalContactsAccess: true));

        global::OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Security.Dtos.UserInfoResponseDto result = global::OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Security.Dtos.UserInfoResponseDto.Map(userInfoResponse);

        Assert.That(result.HasExternalContactsAccess, Is.True);
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenUserInfoHasNoExternalContactsAccess_ReturnsDtoWithHasExternalContactsAccessFalse()
    {
        UserInfoResponse userInfoResponse = CreateUserInfoResponse(_fixture!.CreateUserInfoModel(_random!, hasExternalContactsAccess: false));

        global::OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Security.Dtos.UserInfoResponseDto result = global::OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Security.Dtos.UserInfoResponseDto.Map(userInfoResponse);

        Assert.That(result.HasExternalContactsAccess, Is.False);
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenUserInfoHasDefaultCountryCode_ReturnsDtoWithSameDefaultCountryCode()
    {
        Mock<IUserInfoModel> userInfoModelMock = _fixture!.CreateUserInfoModelMock(_random!);
        userInfoModelMock.Setup(m => m.DefaultCountryCode)
            .Returns("DK");
        UserInfoResponse userInfoResponse = CreateUserInfoResponse(userInfoModelMock.Object);

        global::OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Security.Dtos.UserInfoResponseDto result = global::OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Security.Dtos.UserInfoResponseDto.Map(userInfoResponse);

        Assert.That(result.DefaultCountryCode, Is.EqualTo("DK"));
    }

    private UserInfoResponse CreateUserInfoResponse(IUserInfoModel userInfoModel)
    {
        return new UserInfoResponse(userInfoModel, _fixture!.CreateStaticTexts(_random!));
    }
}