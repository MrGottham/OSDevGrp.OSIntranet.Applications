using AutoFixture;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contact;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contacts;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.SecurityContext;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData;
using System.Globalization;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Features.Queries.Contact;

public abstract class ContactFeatureTestBase : PageFeatureTestBase
{
    #region Methods

    protected static ContactsRequest CreateContactsRequest(Fixture fixture, ISecurityContext? securityContext = null, string? filter = null)
    {
        return new ContactsRequest(Guid.NewGuid(), CultureInfo.InvariantCulture, securityContext ?? fixture.CreateSecurityContext(), filter);
    }

    protected static ContactRequest CreateContactRequest(Fixture fixture, string? externalIdentifier = null, ISecurityContext? securityContext = null)
    {
        return new ContactRequest(Guid.NewGuid(), CultureInfo.InvariantCulture, securityContext ?? fixture.CreateSecurityContext(), externalIdentifier ?? fixture.Create<string>());
    }

    #endregion
}