using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.Exceptions;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests.Extensions;
using OSDevGrp.OSIntranet.WebApi.ClientApi;
using System.Net;
using ContactGatewayImplementation = OSDevGrp.OSIntranet.Bff.ServiceGateways.ContactGateway;

namespace OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests.ContactGateway;

[TestFixture]
public class GetContactsAsyncTests
{
    #region Private variables

    private Mock<IWebApiClient>? _webApiClientMock;
    private Fixture? _fixture;
    private Random? _random;

    #endregion

    [SetUp]
    public void SetUp()
    {
        _webApiClientMock = new Mock<IWebApiClient>();
        _fixture = new Fixture();
        _fixture.Customize<DateOnly>(composer => composer.FromFactory(() => DateOnly.FromDateTime(DateTime.Today)));
        _random = new Random(_fixture.Create<int>());
    }

    [Test]
    [Category("UnitTest")]
    public async Task GetContactsAsync_WhenCalled_AssertContactsAsyncWasCalledOnWebApiClient()
    {
        IContactGateway sut = CreateSut();

        await sut.GetContactsAsync(null);

        _webApiClientMock!.Verify(m => m.ContactsAsync(
                It.Is<string?>(value => value == null),
                It.Is<string>(value => value == ApiVersions.Version1_0),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task GetContactsAsync_WhenCalled_AssertContactsAsyncWasCalledOnWebApiClientWithCancellationTokenEqualToCancellationTokenFromArguments()
    {
        IContactGateway sut = CreateSut();

        CancellationToken cancellationToken = CancellationToken.None;
        await sut.GetContactsAsync(null, cancellationToken);

        _webApiClientMock!.Verify(m => m.ContactsAsync(
                It.Is<string?>(value => value == null),
                It.Is<string>(value => value == ApiVersions.Version1_0),
                It.Is<CancellationToken>(value => value == cancellationToken)),
            Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    [TestCase(" Jane&Doe=1+2 #%? ")]
    public async Task GetContactsAsync_WhenCalledWithFilter_AssertContactsAsyncWasCalledOnWebApiClientWithFilterUnchanged(string? filter)
    {
        IContactGateway sut = CreateSut();

        await sut.GetContactsAsync(filter);

        _webApiClientMock!.Verify(m => m.ContactsAsync(
                It.Is<string?>(value => value == filter),
                It.Is<string>(value => value == ApiVersions.Version1_0),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task GetContactsAsync_WhenCalled_ReturnsContactsFromWebApiClient()
    {
        ICollection<ContactModel> contactModels = CreateContactModels();
        IContactGateway sut = CreateSut(contactModels: contactModels);

        IEnumerable<ContactModel> result = await sut.GetContactsAsync(null);

        Assert.That(result, Is.EqualTo(contactModels));
    }

    [Test]
    [Category("UnitTest")]
    public async System.Threading.Tasks.Task GetContactsAsync_WhenWebApiClientThrowsNonGenericWebApiClientException_ThrowsServiceGatewayExceptionBase()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException((int) HttpStatusCode.BadRequest);
        IContactGateway sut = CreateSut(exception: webApiClientException);

        ServiceGatewayExceptionBase? result = (await Assert.ThrowsAsync<ServiceGatewayBadRequestException>(async () => await sut.GetContactsAsync(null)))!;

        Assert.That(result, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    public async System.Threading.Tasks.Task GetContactsAsync_WhenWebApiClientThrowsGenericWebApiClientExceptionWithErrorModel_ThrowsServiceGatewayExceptionBase()
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException((int) HttpStatusCode.BadRequest, result: _fixture!.CreateErrorModel());
        IContactGateway sut = CreateSut(exception: webApiClientException);

        ServiceGatewayExceptionBase? result = (await Assert.ThrowsAsync<ServiceGatewayBadRequestException>(async () => await sut.GetContactsAsync(null)))!;

        Assert.That(result, Is.Not.Null);
    }

    private IContactGateway CreateSut(ICollection<ContactModel>? contactModels = null, Exception? exception = null)
    {
        if (exception != null)
        {
            _webApiClientMock!.Setup(m => m.ContactsAsync(It.IsAny<string?>(), It.Is<string>(value => value == ApiVersions.Version1_0), It.IsAny<CancellationToken>()))
                .Throws(exception);
        }
        else
        {
            _webApiClientMock!.Setup(m => m.ContactsAsync(It.IsAny<string?>(), It.Is<string>(value => value == ApiVersions.Version1_0), It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult(contactModels ?? CreateContactModels()));
        }

        return new ContactGatewayImplementation(_webApiClientMock!.Object);
    }

    private ICollection<ContactModel> CreateContactModels()
    {
        return _fixture!.CreateMany<ContactModel>(_random!.Next(5, 10)).ToArray();
    }
}