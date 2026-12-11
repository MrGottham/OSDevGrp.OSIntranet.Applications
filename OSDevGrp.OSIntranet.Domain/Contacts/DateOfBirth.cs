using System;
using OSDevGrp.OSIntranet.Domain.Interfaces.Contacts;

namespace OSDevGrp.OSIntranet.Domain.Contacts
{
    public class DateOfBirth : IBirthday
    {
        #region Constructor

        public DateOfBirth(DateOnly date)
        {
            Date = date;
        }

        #endregion

        #region Properties

        public DateOnly Date { get; }

        public ushort Age => CalculateAge(DateOnly.FromDateTime(DateTime.Today));

        #endregion

        #region Methods

        internal ushort CalculateAge(DateOnly today)
        {
            ushort age = Convert.ToUInt16(today.Year - Date.Year);

            if (age > 0 && (Date.Month > today.Month || Date.Month == today.Month && Date.Day > today.Day))
            {
                return Convert.ToUInt16(age - 1);
            }

            return age;
        }

        #endregion
    }
}