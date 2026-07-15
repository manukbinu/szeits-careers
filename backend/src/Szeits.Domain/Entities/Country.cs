using Szeits.Domain.Common;

namespace Szeits.Domain.Entities;

public class Country : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Iso2Code { get; set; } = null!;
    public string Iso3Code { get; set; } = null!;
    public string? PhoneCode { get; set; }
}
