using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.UserInfo;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Shared.Dtos.UserInfoDto;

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
    public void Map_WhenUserInfoModelHasContactsAccess_ReturnsDtoWithHasContactsAccessTrue()
    {
        IUserInfoModel userInfoModel = _fixture!.CreateUserInfoModel(_random!, hasContactsAccess: true);

        global::OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos.UserInfoDto result = global::OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos.UserInfoDto.Map(userInfoModel);

        Assert.That(result.HasContactsAccess, Is.True);
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenUserInfoModelHasNoContactsAccess_ReturnsDtoWithHasContactsAccessFalse()
    {
        IUserInfoModel userInfoModel = _fixture!.CreateUserInfoModel(_random!, hasContactsAccess: false);

        global::OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos.UserInfoDto result = global::OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos.UserInfoDto.Map(userInfoModel);

        Assert.That(result.HasContactsAccess, Is.False);
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenUserInfoModelHasExternalContactsAccess_ReturnsDtoWithHasExternalContactsAccessTrue()
    {
        IUserInfoModel userInfoModel = _fixture!.CreateUserInfoModel(_random!, hasExternalContactsAccess: true);

        global::OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos.UserInfoDto result = global::OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos.UserInfoDto.Map(userInfoModel);

        Assert.That(result.HasExternalContactsAccess, Is.True);
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenUserInfoModelHasNoExternalContactsAccess_ReturnsDtoWithHasExternalContactsAccessFalse()
    {
        IUserInfoModel userInfoModel = _fixture!.CreateUserInfoModel(_random!, hasExternalContactsAccess: false);

        global::OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos.UserInfoDto result = global::OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos.UserInfoDto.Map(userInfoModel);

        Assert.That(result.HasExternalContactsAccess, Is.False);
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenUserInfoModelHasDefaultCountryCode_ReturnsDtoWithSameDefaultCountryCode()
    {
        Mock<IUserInfoModel> userInfoModelMock = _fixture!.CreateUserInfoModelMock(_random!);
        userInfoModelMock.Setup(m => m.DefaultCountryCode)
            .Returns("DK");

        global::OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos.UserInfoDto result = global::OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos.UserInfoDto.Map(userInfoModelMock.Object);

        Assert.That(result.DefaultCountryCode, Is.EqualTo("DK"));
    }

    [Test]
    [Category("UnitTest")]
    public void Map_WhenUserInfoModelHasNoDefaultCountryCode_ReturnsDtoWithNullDefaultCountryCode()
    {
        IUserInfoModel userInfoModel = _fixture!.CreateUserInfoModel(_random!, hasDefaultCountryCode: false);

        global::OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos.UserInfoDto result = global::OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos.UserInfoDto.Map(userInfoModel);

        Assert.That(result.DefaultCountryCode, Is.Null);
    }
}