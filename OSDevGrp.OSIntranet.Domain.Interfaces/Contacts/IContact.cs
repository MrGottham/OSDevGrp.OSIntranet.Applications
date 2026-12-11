using System;
using OSDevGrp.OSIntranet.Domain.Interfaces.Accounting;
using OSDevGrp.OSIntranet.Domain.Interfaces.Contacts.Enums;
using OSDevGrp.OSIntranet.Domain.Interfaces.Core;

namespace OSDevGrp.OSIntranet.Domain.Interfaces.Contacts
{
    public interface IContact : IAuditable
    {
        string InternalIdentifier { get; set; }

        string ExternalIdentifier { get; set; }

        IName Name { get; }

        IAddress Address { get; }

        string PrimaryPhone { get; set; }

        string SecondaryPhone { get; set; }

        string HomePhone { get; set; }

        string MobilePhone { get; set; }

        /// <summary>
        /// Gets the date of birth. Date is the date of birth and Age is the current age, calculated on access.
        /// </summary>
        IBirthday Birthday { get; }

        /// <summary>
        /// Gets the upcoming birthday. Date is the date of the next occurrence and Age is the age the contact turns on that occurrence.
        /// Callers must not use this value as the date of birth.
        /// </summary>
        IBirthday UpcomingBirthday { get; }

        string MailAddress { get; set; }

        ICompany Company { get; set; }

        IContactGroup ContactGroup { get; set; }

        string Acquaintance { get; set; }

        string PersonalHomePage { get; set; }

        int LendingLimit { get; set; }

        IPaymentTerm PaymentTerm { get; set; }

        bool IsMatch(string searchFor, SearchOptions searchOptions);

        /// <summary>
        /// Sets the date of birth from the date part of the given value. Passing null clears it.
        /// </summary>
        void SetBirthday(DateTime? birthday);

        IBirthday GetUpcomingBirthday(DateOnly today);

        string CalculateIdentifier();
    }
}