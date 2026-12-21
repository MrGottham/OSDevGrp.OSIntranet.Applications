using AutoFixture;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.Exceptions;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests.Extensions;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests.SecurityContext;
using OSDevGrp.OSIntranet.WebApi.ClientApi;
using System.Net;
using ContactGatewayImplementation = OSDevGrp.OSIntranet.Bff.ServiceGateways.ContactGateway;

namespace OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests.ContactGateway;

[TestFixture]
public class GetContactAsyncTests
{
    #region Private variables

    private Mock<IWebApiClient>? _webApiClientMock;
    private Fixture? _fixture;

    #endregion

    [SetUp]
    public void SetUp()
    {
        _webApiClientMock = new Mock<IWebApiClient>();
        _fixture = new Fixture();
        _fixture.Customize<DateOnly>(composer => composer.FromFactory(() => DateOnly.FromDateTime(DateTime.Today)));
    }

    [Test]
    [Category("UnitTest")]
    public async Task GetContactAsync_WhenCalled_AssertContactAsyncWasCalledOnWebApiClientWithExternalIdentifierEqualToExternalIdentifierFromArguments()
    {
        IContactGateway sut = CreateSut();

        string externalIdentifier = _fixture!.Create<string>();
        await sut.GetContactAsync(externalIdentifier);

        _webApiClientMock!.Verify(m => m.ContactAsync(
                It.Is<string>(value => value == externalIdentifier),
                It.Is<string>(value => value == ApiVersions.Version1_0),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task GetContactAsync_WhenCalled_ReturnsContactFromWebApiClient()
    {
        ContactModel contactModel = _fixture!.Create<ContactModel>();
        IContactGateway sut = CreateSut(contactModel: contactModel);

        ContactModel result = await sut.GetContactAsync(_fixture.Create<string>());

        Assert.That(result, Is.EqualTo(contactModel));
    }

    [Test]
    [Category("UnitTest")]
    public async System.Threading.Tasks.Task GetContactAsync_WhenWebApiClientThrowsNonGenericWebApiClientException_ThrowsServiceGatewayExceptionBase()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException((int) HttpStatusCode.BadRequest);
        IContactGateway sut = CreateSut(exception: webApiClientException);

        ServiceGatewayExceptionBase? result = (await Assert.ThrowsAsync<ServiceGatewayBadRequestException>(async () => await sut.GetContactAsync(_fixture.Create<string>())))!;

        Assert.That(result, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    public async System.Threading.Tasks.Task GetContactAsync_WhenWebApiClientThrowsGenericWebApiClientExceptionWithErrorModel_ThrowsServiceGatewayExceptionBase()
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException((int) HttpStatusCode.BadRequest, result: _fixture!.CreateErrorModel());
        IContactGateway sut = CreateSut(exception: webApiClientException);

        ServiceGatewayExceptionBase? result = (await Assert.ThrowsAsync<ServiceGatewayBadRequestException>(async () => await sut.GetContactAsync(_fixture.Create<string>())))!;

        Assert.That(result, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    public async System.Threading.Tasks.Task GetContactAsync_WhenWebApiClientThrowsWebApiClientExceptionWithNotFound_ThrowsServiceGatewayNotFoundException()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException((int) HttpStatusCode.NotFound);
        IContactGateway sut = CreateSut(exception: webApiClientException);

        ServiceGatewayNotFoundException? result = await Assert.ThrowsAsync<ServiceGatewayNotFoundException>(async () => await sut.GetContactAsync(_fixture.Create<string>()));

        Assert.That(result!.InnerException, Is.SameAs(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    public async System.Threading.Tasks.Task GetContactAsync_WhenWebApiClientThrowsWebApiClientExceptionWithForbidden_ThrowsServiceGatewayForbiddenException()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException((int) HttpStatusCode.Forbidden);
        IContactGateway sut = CreateSut(exception: webApiClientException);

        ServiceGatewayForbiddenException? result = await Assert.ThrowsAsync<ServiceGatewayForbiddenException>(async () => await sut.GetContactAsync(_fixture.Create<string>()));

        Assert.That(result!.InnerException, Is.SameAs(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    public void AddServiceGateways_WhenCalled_RegistersContactGateway()
    {
        IServiceCollection services = new ServiceCollection();
        services.AddServiceGateways<LocalSecurityContextProvider>(new ConfigurationBuilder().Build());
        services.AddSingleton(_webApiClientMock!.Object);
        using ServiceProvider serviceProvider = services.BuildServiceProvider();

        IContactGateway result = serviceProvider.GetRequiredService<IContactGateway>();

        Assert.That(result, Is.InstanceOf<ContactGatewayImplementation>());
    }

    private IContactGateway CreateSut(ContactModel? contactModel = null, Exception? exception = null)
    {
        if (exception != null)
        {
            _webApiClientMock!.Setup(m => m.ContactAsync(It.IsAny<string>(), It.Is<string>(value => value == ApiVersions.Version1_0), It.IsAny<CancellationToken>()))
                .Throws(exception);
        }
        else
        {
            _webApiClientMock!.Setup(m => m.ContactAsync(It.IsAny<string>(), It.Is<string>(value => value == ApiVersions.Version1_0), It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult(contactModel ?? _fixture!.Create<ContactModel>()));
        }

        return new ContactGatewayImplementation(_webApiClientMock!.Object);
    }
}