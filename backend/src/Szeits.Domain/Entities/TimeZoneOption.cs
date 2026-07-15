using Szeits.Domain.Common;

namespace Szeits.Domain.Entities;

/// <summary>Maps to the spec's "TimeZones" table. Named TimeZoneOption (not TimeZone/TimeZoneInfo)
/// to avoid colliding with the implicitly-usable System.TimeZone and System.TimeZoneInfo.</summary>
public class TimeZoneOption : BaseEntity
{
    /// <summary>IANA id, e.g. "Asia/Dubai" — the source of truth for conversions (DST-safe).</summary>
    public string IanaId { get; set; } = null!;
    public string DisplayName { get; set; } = null!;

    /// <summary>Display hint only, not authoritative (varies with DST) — resolve from IanaId client-side.</summary>
    public int UtcOffsetMinutes { get; set; }
}
