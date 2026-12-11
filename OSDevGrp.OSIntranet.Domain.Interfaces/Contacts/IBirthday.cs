using System;

namespace OSDevGrp.OSIntranet.Domain.Interfaces.Contacts
{
    /// <summary>
    /// Describes a birthday. Its meaning depends on the supplying member: a date of birth with current age, or an upcoming occurrence with the age on that occurrence.
    /// </summary>
    public interface IBirthday
    {
        DateOnly Date { get; }

        ushort Age { get; }
    }
}