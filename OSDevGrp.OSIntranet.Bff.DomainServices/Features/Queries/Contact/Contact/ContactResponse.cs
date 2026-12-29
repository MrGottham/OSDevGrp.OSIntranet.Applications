using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contact;

public class ContactResponse : PageResponseBase
{
    #region Constructor

    public ContactResponse(ContactModel contact, IContactTexts dynamicTexts, IReadOnlyDictionary<StaticTextKey, string> staticTexts)
        : base(staticTexts)
    {
        Contact = contact;
        DynamicTexts = dynamicTexts;
    }

    #endregion

    #region Properties

    public ContactModel Contact { get; }

    public IContactTexts DynamicTexts { get; }

    #endregion
}