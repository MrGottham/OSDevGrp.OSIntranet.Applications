using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using AutoFixture;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.BusinessLogic.Interfaces.Contacts.Queries;
using OSDevGrp.OSIntranet.Domain.Interfaces.Contacts;
using OSDevGrp.OSIntranet.Domain.Security;
using OSDevGrp.OSIntranet.Domain.TestHelpers;

namespace OSDevGrp.OSIntranet.WebApi.Tests.Host
{
    [TestFixture]
    internal sealed class ContactsRouteTests
    {
        #region Fields

        private WebApiHostFactory _factory;
        private HttpClient _client;

        #endregion

        #region Setup/Teardown

        [SetUp]
        public void SetUp()
        {
            _factory = new WebApiHostFactory();
            _client = _factory.CreateApiClient();
        }

        [TearDown]
        public void TearDown()
        {
            _client.Dispose();
            _factory.Dispose();
        }

        #endregion

        #region Tests

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterIsOmitted_ReturnsOk(string route)
        {
            SetUpContactCollectionQuery();

            using HttpResponseMessage response = await SendAsync(route, null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterIsOmitted_DispatchesContactCollectionQuery(string route)
        {
            SetUpContactCollectionQuery();

            using HttpResponseMessage response = await SendAsync(route, null);

            _factory.QueryBusMock.Verify(mock => mock.QueryAsync<IGetContactCollectionQuery, IEnumerable<IContact>>(It.IsAny<IGetContactCollectionQuery>()), Times.Once);
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterIsOmitted_DoesNotDispatchMatchingContactCollectionQuery(string route)
        {
            SetUpContactCollectionQuery();

            using HttpResponseMessage response = await SendAsync(route, null);

            _factory.QueryBusMock.Verify(mock => mock.QueryAsync<IGetMatchingContactCollectionQuery, IEnumerable<IContact>>(It.IsAny<IGetMatchingContactCollectionQuery>()), Times.Never);
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterIsWhitespaceWithin256Characters_ReturnsOk(string route)
        {
            SetUpContactCollectionQuery();

            using HttpResponseMessage response = await SendAsync(route, new string(' ', 256));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterIsWhitespaceWithin256Characters_DispatchesContactCollectionQuery(string route)
        {
            SetUpContactCollectionQuery();

            using HttpResponseMessage response = await SendAsync(route, new string(' ', 256));

            _factory.QueryBusMock.Verify(mock => mock.QueryAsync<IGetContactCollectionQuery, IEnumerable<IContact>>(It.IsAny<IGetContactCollectionQuery>()), Times.Once);
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterIsWhitespaceWithin256Characters_DoesNotDispatchMatchingContactCollectionQuery(string route)
        {
            SetUpContactCollectionQuery();

            using HttpResponseMessage response = await SendAsync(route, new string(' ', 256));

            _factory.QueryBusMock.Verify(mock => mock.QueryAsync<IGetMatchingContactCollectionQuery, IEnumerable<IContact>>(It.IsAny<IGetMatchingContactCollectionQuery>()), Times.Never);
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterIsNonBlankWithin256Characters_ReturnsOk(string route)
        {
            string filter = new string('a', 256);
            SetUpMatchingContactCollectionQuery(filter);

            using HttpResponseMessage response = await SendAsync(route, filter);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterIsNonBlankWithin256Characters_DispatchesMatchingContactCollectionQueryWithFilter(string route)
        {
            string filter = new string('a', 256);
            SetUpMatchingContactCollectionQuery(filter);

            using HttpResponseMessage response = await SendAsync(route, filter);

            _factory.QueryBusMock.Verify(mock => mock.QueryAsync<IGetMatchingContactCollectionQuery, IEnumerable<IContact>>(It.Is<IGetMatchingContactCollectionQuery>(query => query.SearchFor == filter)), Times.Once);
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterIsNonBlankWithin256Characters_DoesNotDispatchContactCollectionQuery(string route)
        {
            string filter = new string('a', 256);
            SetUpMatchingContactCollectionQuery(filter);

            using HttpResponseMessage response = await SendAsync(route, filter);

            _factory.QueryBusMock.Verify(mock => mock.QueryAsync<IGetContactCollectionQuery, IEnumerable<IContact>>(It.IsAny<IGetContactCollectionQuery>()), Times.Never);
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterExceeds256Characters_ReturnsBadRequest(string route)
        {
            using HttpResponseMessage response = await SendAsync(route, new string('a', 257));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterExceeds256Characters_ReturnsProblemDetailsContentType(string route)
        {
            using HttpResponseMessage response = await SendAsync(route, new string('a', 257));

            Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterExceeds256Characters_ReturnsProblemDetailsWithFilterError(string route)
        {
            using HttpResponseMessage response = await SendAsync(route, new string('a', 257));

            JsonElement problem = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.That(problem.GetProperty("errors").TryGetProperty("filter", out _), Is.True);
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterExceeds256Characters_DoesNotDispatchContactCollectionQuery(string route)
        {
            using HttpResponseMessage response = await SendAsync(route, new string('a', 257));

            _factory.QueryBusMock.Verify(mock => mock.QueryAsync<IGetContactCollectionQuery, IEnumerable<IContact>>(It.IsAny<IGetContactCollectionQuery>()), Times.Never);
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterExceeds256Characters_DoesNotDispatchMatchingContactCollectionQuery(string route)
        {
            using HttpResponseMessage response = await SendAsync(route, new string('a', 257));

            _factory.QueryBusMock.Verify(mock => mock.QueryAsync<IGetMatchingContactCollectionQuery, IEnumerable<IContact>>(It.IsAny<IGetMatchingContactCollectionQuery>()), Times.Never);
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenWhitespaceFilterExceeds256Characters_ReturnsOk(string route)
        {
            SetUpContactCollectionQuery();

            using HttpResponseMessage response = await SendAsync(route, new string(' ', 257));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenWhitespaceFilterExceeds256Characters_DispatchesContactCollectionQuery(string route)
        {
            SetUpContactCollectionQuery();

            using HttpResponseMessage response = await SendAsync(route, new string(' ', 257));

            _factory.QueryBusMock.Verify(mock => mock.QueryAsync<IGetContactCollectionQuery, IEnumerable<IContact>>(It.IsAny<IGetContactCollectionQuery>()), Times.Once);
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenWhitespaceFilterExceeds256Characters_DoesNotDispatchMatchingContactCollectionQuery(string route)
        {
            SetUpContactCollectionQuery();

            using HttpResponseMessage response = await SendAsync(route, new string(' ', 257));

            _factory.QueryBusMock.Verify(mock => mock.QueryAsync<IGetMatchingContactCollectionQuery, IEnumerable<IContact>>(It.IsAny<IGetMatchingContactCollectionQuery>()), Times.Never);
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterIsOmittedAndDisplayNamesDiffer_ReturnsContactsOrderedByDisplayName(string route)
        {
            SetUpContactCollectionQuery(
            [
                BuildContactMock("beta", "1").Object,
                BuildContactMock("gamma", "2").Object,
                BuildContactMock("Alpha", "3").Object
            ]);

            using HttpResponseMessage response = await SendAsync(route, null);

            Assert.That(await GetExternalIdentifiersAsync(response), Is.EqualTo(new[] { "3", "1", "2" }));
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterIsOmittedAndDisplayNamesAreEqual_ReturnsContactsOrderedByExternalIdentifier(string route)
        {
            SetUpContactCollectionQuery(
            [
                BuildContactMock("Same", "b").Object,
                BuildContactMock("Same", "a").Object
            ]);

            using HttpResponseMessage response = await SendAsync(route, null);

            Assert.That(await GetExternalIdentifiersAsync(response), Is.EqualTo(new[] { "a", "b" }));
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterIsNonBlankAndDisplayNamesDiffer_ReturnsContactsOrderedByDisplayName(string route)
        {
            SetUpMatchingContactCollectionQuery("alpha",
            [
                BuildContactMock("beta", "1").Object,
                BuildContactMock("gamma", "2").Object,
                BuildContactMock("Alpha", "3").Object
            ]);

            using HttpResponseMessage response = await SendAsync(route, "alpha");

            Assert.That(await GetExternalIdentifiersAsync(response), Is.EqualTo(new[] { "3", "1", "2" }));
        }

        [TestCase("/api/contact")]
        [TestCase("/api/contact/contacts")]
        [Category("IntegrationTest")]
        public async Task ContactsAsync_WhenFilterIsNonBlankAndDisplayNamesAreEqual_ReturnsContactsOrderedByExternalIdentifier(string route)
        {
            SetUpMatchingContactCollectionQuery("same",
            [
                BuildContactMock("Same", "b").Object,
                BuildContactMock("Same", "a").Object
            ]);

            using HttpResponseMessage response = await SendAsync(route, "same");

            Assert.That(await GetExternalIdentifiersAsync(response), Is.EqualTo(new[] { "a", "b" }));
        }

        #endregion

        #region Methods

        private void SetUpContactCollectionQuery(IEnumerable<IContact> contacts = null)
        {
            _factory.QueryBusMock.Setup(mock => mock.QueryAsync<IGetContactCollectionQuery, IEnumerable<IContact>>(It.IsAny<IGetContactCollectionQuery>()))
                .ReturnsAsync(contacts ?? new List<IContact>());
        }

        private void SetUpMatchingContactCollectionQuery(string filter, IEnumerable<IContact> contacts = null)
        {
            _factory.QueryBusMock.Setup(mock => mock.QueryAsync<IGetMatchingContactCollectionQuery, IEnumerable<IContact>>(It.Is<IGetMatchingContactCollectionQuery>(query => query.SearchFor == filter)))
                .ReturnsAsync(contacts ?? new List<IContact>());
        }

        private static Mock<IContact> BuildContactMock(string displayName, string externalIdentifier)
        {
            Mock<IContact> contact = new Fixture().BuildContactMock(externalIdentifier: externalIdentifier);
            contact.Setup(mock => mock.Name).Returns(new Fixture().BuildNameMock(displayName).Object);

            return contact;
        }

        private static async Task<string[]> GetExternalIdentifiersAsync(HttpResponseMessage response)
        {
            JsonElement[] contacts = await response.Content.ReadFromJsonAsync<JsonElement[]>();

            return contacts.Select(contact => contact.GetProperty("externalIdentifier").GetString()).ToArray();
        }

        private Task<HttpResponseMessage> SendAsync(string route, string filter)
        {
            string url = filter == null ? route : $"{route}?filter={Uri.EscapeDataString(filter)}";
            HttpRequestMessage request = new(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue(JwtBearerDefaults.AuthenticationScheme, WebApiHostFactory.CreateAccessToken(
            [
                new Claim(ClaimHelper.ContactsClaimType, "true"),
                new Claim(ClaimHelper.MicrosoftTokenClaimType, WebApiHostFactory.CreateMicrosoftTokenClaimValue())
            ]));

            return _client.SendAsync(request);
        }

        #endregion
    }
}