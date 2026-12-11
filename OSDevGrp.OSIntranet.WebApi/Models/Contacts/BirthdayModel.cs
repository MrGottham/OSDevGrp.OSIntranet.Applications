using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace OSDevGrp.OSIntranet.WebApi.Models.Contacts;

public class BirthdayModel
{
    [Required]
    [JsonRequired]
    public DateOnly Birthday { get; set; }

    [Required]
    [Range(0, ushort.MaxValue)]
    [JsonRequired]
    public ushort Age { get; set; }
}