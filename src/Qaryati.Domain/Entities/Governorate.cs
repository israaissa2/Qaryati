using Qaryati.Domain.Common;

namespace Qaryati.Domain.Entities;

public sealed class Governorate : Entity
{
    public string NameAr { get; set; } = string.Empty;

    public string NameEn { get; set; } = string.Empty;
}
