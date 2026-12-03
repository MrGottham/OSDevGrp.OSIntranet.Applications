using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.UserInfo;
using System.ComponentModel.DataAnnotations;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Shared.Dtos.UserInfoDto;

[TestFixture]
public class ValidationTests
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
    public void Validate_WhenDefaultCountryCodeIsNull_ReturnsNoDefaultCountryCodeErrors()
    {
        bool result = HasDefaultCountryCodeErrors(null);

        Assert.That(result, Is.False);
    }

    [TestCase("D")]
    [TestCase("DK")]
    [TestCase("ABCD")]
    [Category("UnitTest")]
    public void Validate_WhenDefaultCountryCodeIsOneToFourUppercaseLetters_ReturnsNoDefaultCountryCodeErrors(string defaultCountryCode)
    {
        bool result = HasDefaultCountryCodeErrors(defaultCountryCode);

        Assert.That(result, Is.False);
    }

    [TestCase("")]
    [TestCase("ABCDE")]
    [TestCase("dk")]
    [TestCase("D1")]
    [Category("UnitTest")]
    public void Validate_WhenDefaultCountryCodeIsInvalid_ReturnsDefaultCountryCodeErrors(string defaultCountryCode)
    {
        bool result = HasDefaultCountryCodeErrors(defaultCountryCode);

        Assert.That(result, Is.True);
    }

    private bool HasDefaultCountryCodeErrors(string? defaultCountryCode)
    {
        Mock<IUserInfoModel> userInfoModelMock = _fixture!.CreateUserInfoModelMock(_random!);
        userInfoModelMock.Setup(m => m.DefaultCountryCode)
            .Returns(defaultCountryCode);
        global::OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos.UserInfoDto userInfoDto = global::OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos.UserInfoDto.Map(userInfoModelMock.Object);

        List<ValidationResult> validationResults = new List<ValidationResult>();
        Validator.TryValidateObject(userInfoDto, new ValidationContext(userInfoDto), validationResults, validateAllProperties: true);

        return validationResults.Any(validationResult => validationResult.MemberNames.Contains(nameof(global::OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos.UserInfoDto.DefaultCountryCode)));
    }
}