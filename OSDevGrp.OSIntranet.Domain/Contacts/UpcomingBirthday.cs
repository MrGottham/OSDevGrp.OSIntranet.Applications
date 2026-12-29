using System;
using OSDevGrp.OSIntranet.Domain.Interfaces.Contacts;

namespace OSDevGrp.OSIntranet.Domain.Contacts
{
    public class UpcomingBirthday : IBirthday
    {
        #region Constructor

        public UpcomingBirthday(DateOnly date, ushort age)
        {
            Date = date;
            Age = age;
        }

        #endregion

        #region Properties

        public DateOnly Date { get; }

        public ushort Age { get; }

        #endregion
    }
}