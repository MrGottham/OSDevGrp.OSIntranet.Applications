using System;

namespace OSDevGrp.OSIntranet.Domain.Interfaces.Contacts
{
    public interface IBirthday
    {
        DateOnly Date { get; }

        ushort Age { get; }
    }
}