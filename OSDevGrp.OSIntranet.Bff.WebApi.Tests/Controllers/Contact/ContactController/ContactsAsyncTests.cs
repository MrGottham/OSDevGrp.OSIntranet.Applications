using AutoFixture;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contacts;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Cqs;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.SecurityContext;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData;
using OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos;
using OSDevGrp.OSIntranet.Bff.WebApi.Tests.Shared.Dtos;
using OSDevGrp.OSIntranet.WebApi.ClientApi;
using System.Globalization;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Contact.ContactController;

[TestFixture]
public class ContactsAsyncTests
{
    #region Private variables

    private Mock<ISecurityContext> _securityContextMock = null!;
    private Mock<ISecurityContextProvider> _securityContextProviderMock = null!;
    private Mock<IQueryFeature<ContactsRequest, ContactsResponse>> _queryFeatureMock = null!;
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
        _queryFeatureMock = new Mock<IQueryFeature<ContactsRequest, ContactsResponse>>();
        _fixture = new Fixture();
        _random = new Random(_fixture.Create<int>());
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactsAsync_WhenCalled_AssertGetCurrentSecurityContextAsyncWasCalledWithGivenCancellationToken()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();
        using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

        await sut.ContactsAsync(_queryFeatureMock.Object, cancellationTokenSource.Token);

        _securityContextProviderMock.Verify(m => m.GetCurrentSecurityContextAsync(cancellationTokenSource.Token), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactsAsync_WhenCalled_AssertRequestIdIsNotEmpty()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();

        await sut.ContactsAsync(_queryFeatureMock.Object, CancellationToken.None);

        _queryFeatureMock.Verify(m => m.ExecuteAsync(It.Is<ContactsRequest>(request => request.RequestId != Guid.Empty), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactsAsync_WhenCalled_AssertFormatProviderIsFromDependencies()
    {
        IFormatProvider formatProvider = CultureInfo.InvariantCulture;
        WebApi.Controllers.Contact.ContactController sut = CreateSut(formatProvider);

        await sut.ContactsAsync(_queryFeatureMock.Object, CancellationToken.None);

        _queryFeatureMock.Verify(m => m.ExecuteAsync(It.Is<ContactsRequest>(request => request.FormatProvider == formatProvider), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactsAsync_WhenCalled_AssertSecurityContextIsFromProvider()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();

        await sut.ContactsAsync(_queryFeatureMock.Object, CancellationToken.None);

        _queryFeatureMock.Verify(m => m.ExecuteAsync(It.Is<ContactsRequest>(request => request.SecurityContext == _securityContextMock.Object), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactsAsync_WhenCalled_AssertExecuteAsyncWasCalledWithGivenCancellationToken()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();
        using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

        await sut.ContactsAsync(_queryFeatureMock.Object, cancellationTokenSource.Token);

        _queryFeatureMock.Verify(m => m.ExecuteAsync(It.IsAny<ContactsRequest>(), cancellationTokenSource.Token), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactsAsync_WhenCalled_ReturnsOkObjectResult()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();

        IActionResult result = await sut.ContactsAsync(_queryFeatureMock.Object, CancellationToken.None);

        Assert.That(result, Is.TypeOf<OkObjectResult>());
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactsAsync_WhenCalled_ReturnsContactsResponseDto()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();

        OkObjectResult result = (OkObjectResult)await sut.ContactsAsync(_queryFeatureMock.Object, CancellationToken.None);

        Assert.That(result.Value, Is.TypeOf<ContactsResponseDto>());
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactsAsync_WhenCalled_ReturnsAllContacts()
    {
        ContactsResponse response = CreateContactsResponse();
        WebApi.Controllers.Contact.ContactController sut = CreateSut(contactsResponse: response);

        OkObjectResult result = (OkObjectResult)await sut.ContactsAsync(_queryFeatureMock.Object, CancellationToken.None);
        ContactsResponseDto dto = (ContactsResponseDto)result.Value!;

        Assert.That(dto.Contacts.Select(contact => contact.ExternalIdentifier), Is.EqualTo(response.Contacts.Select(contact => contact.ExternalIdentifier)));
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactsAsync_WhenCalled_ReturnsNonEmptyContacts()
    {
        WebApi.Controllers.Contact.ContactController sut = CreateSut();

        OkObjectResult result = (OkObjectResult)await sut.ContactsAsync(_queryFeatureMock.Object, CancellationToken.None);
        ContactsResponseDto dto = (ContactsResponseDto)result.Value!;

        Assert.That(dto.Contacts, Has.Count.EqualTo(3));
    }

    private WebApi.Controllers.Contact.ContactController CreateSut(IFormatProvider? formatProvider = null, ContactsResponse? contactsResponse = null)
    {
        _queryFeatureMock.Setup(m => m.ExecuteAsync(It.IsAny<ContactsRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(contactsResponse ?? CreateContactsResponse());

        return new WebApi.Controllers.Contact.ContactController(formatProvider ?? CultureInfo.InvariantCulture, _securityContextProviderMock.Object);
    }

    private ContactsResponse CreateContactsResponse()
    {
        IReadOnlyCollection<ContactModel> contacts =
        [
            _fixture.CreateContactModel(),
            _fixture.CreateContactModel(),
            _fixture.CreateContactModel()
        ];
        IReadOnlyDictionary<StaticTextKey, string> staticTexts = _fixture.CreateStaticTexts(_random);

        return new ContactsResponse(contacts, staticTexts);
    }
}