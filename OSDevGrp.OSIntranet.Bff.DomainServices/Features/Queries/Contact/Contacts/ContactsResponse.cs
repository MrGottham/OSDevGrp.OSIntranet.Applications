using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contacts;

public class ContactsResponse : PageResponseBase
{
    #region Constructor

    public ContactsResponse(IReadOnlyCollection<ContactModel> contacts, IReadOnlyDictionary<StaticTextKey, string> staticTexts)
        : base(staticTexts)
    {
        Contacts = contacts;
    }

    #endregion

    #region Properties

    public IReadOnlyCollection<ContactModel> Contacts { get; }

    #endregion
}