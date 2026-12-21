using AutoFixture;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contact;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Cqs;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.SecurityContext;
using OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos;
using OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Contact.Dtos;
using System.Globalization;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Contact.ContactController;

[TestFixture]
public class ContactAsyncTests
{
    #region Private variables

    private Mock<ISecurityContext> _securityContextMock = null!;
    private Mock<ISecurityContextProvider> _securityContextProviderMock = null!;
    private Mock<IQueryFeature<ContactRequest, ContactResponse>> _queryFeatureMock = null!;
    private Fixture _fixture = null!;

    #endregion

    [SetUp]
    public void SetUp()
    {
        _securityContextMock = new Mock<ISecurityContext>();
        _securityContextProviderMock = new Mock<ISecurityContextProvider>();
        _securityContextProviderMock.Setup(m => m.GetCurrentSecurityContextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(_securityContextMock.Object);
        _queryFeatureMock = new Mock<IQueryFeature<ContactRequest, ContactResponse>>();
        _fixture = new Fixture();
        _queryFeatureMock.Setup(m => m.ExecuteAsync(It.IsAny<ContactRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(_fixture.CreateContactResponse());
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactAsync_WhenCalled_AssertGetCurrentSecurityContextAsyncWasCalledWithGivenCancellationToken()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();
        using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

        await sut.ContactAsync(_queryFeatureMock.Object, "contact-123", cancellationTokenSource.Token);

        _securityContextProviderMock.Verify(m => m.GetCurrentSecurityContextAsync(cancellationTokenSource.Token), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactAsync_WhenCalled_AssertRequestIdIsNotEmpty()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();

        await sut.ContactAsync(_queryFeatureMock.Object, "contact-123", CancellationToken.None);

        _queryFeatureMock.Verify(m => m.ExecuteAsync(It.Is<ContactRequest>(request => request.RequestId != Guid.Empty), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactAsync_WhenCalled_AssertExternalIdentifierIsFromRoute()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();
        const string externalIdentifier = "contact-123";

        await sut.ContactAsync(_queryFeatureMock.Object, externalIdentifier, CancellationToken.None);

        _queryFeatureMock.Verify(m => m.ExecuteAsync(It.Is<ContactRequest>(request => request.ExternalIdentifier == externalIdentifier), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactAsync_WhenCalled_AssertFormatProviderIsFromDependencies()
    {
        IFormatProvider formatProvider = CultureInfo.InvariantCulture;
        WebApi.Controllers.Contact.ContactController sut = CreateSut(formatProvider);

        await sut.ContactAsync(_queryFeatureMock.Object, "contact-123", CancellationToken.None);

        _queryFeatureMock.Verify(m => m.ExecuteAsync(It.Is<ContactRequest>(request => request.FormatProvider == formatProvider), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactAsync_WhenCalled_AssertSecurityContextIsFromProvider()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();

        await sut.ContactAsync(_queryFeatureMock.Object, "contact-123", CancellationToken.None);

        _queryFeatureMock.Verify(m => m.ExecuteAsync(It.Is<ContactRequest>(request => request.SecurityContext == _securityContextMock.Object), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactAsync_WhenCalled_AssertExecuteAsyncWasCalledWithGivenCancellationToken()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();
        using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

        await sut.ContactAsync(_queryFeatureMock.Object, "contact-123", cancellationTokenSource.Token);

        _queryFeatureMock.Verify(m => m.ExecuteAsync(It.IsAny<ContactRequest>(), cancellationTokenSource.Token), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactAsync_WhenCalled_ReturnsOkObjectResult()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();

        IActionResult result = await sut.ContactAsync(_queryFeatureMock.Object, "contact-123", CancellationToken.None);

        Assert.That(result, Is.TypeOf<OkObjectResult>());
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactAsync_WhenCalled_ReturnsContactResponseDto()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();

        OkObjectResult result = (OkObjectResult)await sut.ContactAsync(_queryFeatureMock.Object, "contact-123", CancellationToken.None);

        Assert.That(result.Value, Is.TypeOf<ContactResponseDto>());
    }

    private WebApi.Controllers.Contact.ContactController CreateSut(IFormatProvider? formatProvider = null)
    {
        return new WebApi.Controllers.Contact.ContactController(formatProvider ?? CultureInfo.InvariantCulture, _securityContextProviderMock.Object);
    }
}