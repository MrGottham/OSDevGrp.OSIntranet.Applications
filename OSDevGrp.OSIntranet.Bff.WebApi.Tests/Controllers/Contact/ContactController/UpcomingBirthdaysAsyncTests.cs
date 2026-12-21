using AutoFixture;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.UpcomingBirthdays;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Cqs;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.SecurityContext;
using OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos;
using OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Contact.Dtos;
using OSDevGrp.OSIntranet.Bff.WebApi.Tests.Shared.Dtos;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Contact.ContactController;

[TestFixture]
public class UpcomingBirthdaysAsyncTests
{
    #region Private variables

    private Mock<ISecurityContext> _securityContextMock = null!;
    private Mock<ISecurityContextProvider> _securityContextProviderMock = null!;
    private Mock<IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse>> _queryFeatureMock = null!;
    private Fixture _fixture = null!;
    private Random _random = null!;

    #endregion

    [SetUp]
    public void SetUp()
    {
        _securityContextMock = new Mock<ISecurityContext>();
        _securityContextProviderMock = new Mock<ISecurityContextProvider>();
        _securityContextProviderMock.Setup(m => m.GetCurrentSecurityContextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(_securityContextMock.Object);
        _queryFeatureMock = new Mock<IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse>>();
        _fixture = new Fixture();
        _random = new Random(_fixture.Create<int>());
    }

    [Test]
    [Category("UnitTest")]
    public async Task UpcomingBirthdaysAsync_WhenCalled_AssertGetCurrentSecurityContextAsyncWasCalledWithGivenCancellationToken()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();
        using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

        await sut.UpcomingBirthdaysAsync(_queryFeatureMock.Object, 30, cancellationTokenSource.Token);

        _securityContextProviderMock.Verify(m => m.GetCurrentSecurityContextAsync(cancellationTokenSource.Token), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task UpcomingBirthdaysAsync_WhenCalled_AssertRequestIdIsNotEmpty()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();

        await sut.UpcomingBirthdaysAsync(_queryFeatureMock.Object, 30, CancellationToken.None);

        _queryFeatureMock.Verify(m => m.ExecuteAsync(It.Is<UpcomingBirthdaysRequest>(request => request.RequestId != Guid.Empty), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task UpcomingBirthdaysAsync_WhenCalled_AssertFormatProviderIsFromDependencies()
    {
        IFormatProvider formatProvider = CultureInfo.InvariantCulture;
        WebApi.Controllers.Contact.ContactController sut = CreateSut(formatProvider);

        await sut.UpcomingBirthdaysAsync(_queryFeatureMock.Object, 30, CancellationToken.None);

        _queryFeatureMock.Verify(m => m.ExecuteAsync(It.Is<UpcomingBirthdaysRequest>(request => request.FormatProvider == formatProvider), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task UpcomingBirthdaysAsync_WhenCalled_AssertSecurityContextIsFromProvider()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();

        await sut.UpcomingBirthdaysAsync(_queryFeatureMock.Object, 30, CancellationToken.None);

        _queryFeatureMock.Verify(m => m.ExecuteAsync(It.Is<UpcomingBirthdaysRequest>(request => request.SecurityContext == _securityContextMock.Object), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task UpcomingBirthdaysAsync_WhenCalled_AssertWithinDaysIsForwardedToRequest()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();

        await sut.UpcomingBirthdaysAsync(_queryFeatureMock.Object, 30, CancellationToken.None);

        _queryFeatureMock.Verify(m => m.ExecuteAsync(It.Is<UpcomingBirthdaysRequest>(request => request.WithinDays == 30), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task UpcomingBirthdaysAsync_WhenCalled_AssertExecuteAsyncWasCalledWithGivenCancellationToken()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();
        using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

        await sut.UpcomingBirthdaysAsync(_queryFeatureMock.Object, 30, cancellationTokenSource.Token);

        _queryFeatureMock.Verify(m => m.ExecuteAsync(It.IsAny<UpcomingBirthdaysRequest>(), cancellationTokenSource.Token), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task UpcomingBirthdaysAsync_WhenCalled_ReturnsOkObjectResult()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();

        IActionResult result = await sut.UpcomingBirthdaysAsync(_queryFeatureMock.Object, 30, CancellationToken.None);

        Assert.That(result, Is.TypeOf<OkObjectResult>());
    }

    [Test]
    [Category("UnitTest")]
    public async Task UpcomingBirthdaysAsync_WhenCalled_ReturnsUpcomingBirthdaysResponseDto()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();

        OkObjectResult result = (OkObjectResult)await sut.UpcomingBirthdaysAsync(_queryFeatureMock.Object, 30, CancellationToken.None);

        Assert.That(result.Value, Is.TypeOf<UpcomingBirthdaysResponseDto>());
    }

    [Test]
    [Category("UnitTest")]
    public async Task UpcomingBirthdaysAsync_WhenCalled_ReturnsAllUpcomingBirthdays()
    {
        UpcomingBirthdaysResponse response = CreateUpcomingBirthdaysResponse();
        WebApi.Controllers.Contact.ContactController sut = CreateSut(upcomingBirthdaysResponse: response);

        OkObjectResult result = (OkObjectResult)await sut.UpcomingBirthdaysAsync(_queryFeatureMock.Object, 30, CancellationToken.None);
        UpcomingBirthdaysResponseDto dto = (UpcomingBirthdaysResponseDto)result.Value!;

        Assert.That(dto.UpcomingBirthdays.Select(item => item.ExternalIdentifier), Is.EqualTo(response.UpcomingBirthdays.Select(entry => entry.Contact.ExternalIdentifier)));
    }

    [Test]
    [Category("UnitTest")]
    public void UpcomingBirthdaysAsync_WhenWithinDaysParameterIsInspected_IsRequired()
    {
        ParameterInfo parameter = GetWithinDaysParameter();

        Assert.That(parameter.GetCustomAttribute<RequiredAttribute>(), Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    public void UpcomingBirthdaysAsync_WhenWithinDaysParameterIsInspected_HasRangeMinimumOf0()
    {
        System.ComponentModel.DataAnnotations.RangeAttribute? range = GetWithinDaysParameter().GetCustomAttribute<System.ComponentModel.DataAnnotations.RangeAttribute>();

        Assert.That(range!.Minimum, Is.EqualTo(0));
    }

    [Test]
    [Category("UnitTest")]
    public void UpcomingBirthdaysAsync_WhenWithinDaysParameterIsInspected_HasRangeMaximumOf365()
    {
        System.ComponentModel.DataAnnotations.RangeAttribute? range = GetWithinDaysParameter().GetCustomAttribute<System.ComponentModel.DataAnnotations.RangeAttribute>();

        Assert.That(range!.Maximum, Is.EqualTo(365));
    }

    private static ParameterInfo GetWithinDaysParameter()
    {
        return typeof(WebApi.Controllers.Contact.ContactController)
            .GetMethod(nameof(WebApi.Controllers.Contact.ContactController.UpcomingBirthdaysAsync))!
            .GetParameters()
            .Single(parameter => parameter.Name == "withinDays");
    }

    private WebApi.Controllers.Contact.ContactController CreateSut(IFormatProvider? formatProvider = null, UpcomingBirthdaysResponse? upcomingBirthdaysResponse = null)
    {
        _queryFeatureMock.Setup(m => m.ExecuteAsync(It.IsAny<UpcomingBirthdaysRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(upcomingBirthdaysResponse ?? CreateUpcomingBirthdaysResponse());

        return new WebApi.Controllers.Contact.ContactController(formatProvider ?? CultureInfo.InvariantCulture, _securityContextProviderMock.Object);
    }

    private UpcomingBirthdaysResponse CreateUpcomingBirthdaysResponse()
    {
        IReadOnlyCollection<UpcomingBirthdayEntry> upcomingBirthdays =
        [
            _fixture.CreateUpcomingBirthdayEntry(),
            _fixture.CreateUpcomingBirthdayEntry(),
            _fixture.CreateUpcomingBirthdayEntry()
        ];
        IReadOnlyDictionary<StaticTextKey, string> staticTexts = _fixture.CreateStaticTexts(_random);

        return new UpcomingBirthdaysResponse(upcomingBirthdays, staticTexts);
    }
}