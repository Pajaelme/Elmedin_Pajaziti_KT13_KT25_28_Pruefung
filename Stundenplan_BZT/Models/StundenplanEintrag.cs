using System;
using System.Collections.Generic;

namespace Stundenplan_BZT.Models;

public partial class StundenplanEintrag
{
    public int EintragId { get; set; }

    public int KlasseId { get; set; }

    public DateOnly Datum { get; set; }

    public TimeOnly UhrzeitVon { get; set; }

    public TimeOnly UhrzeitBis { get; set; }

    public int LehrerId { get; set; }

    public int SchulzimmerId { get; set; }

    public DateTime ErfasstAm { get; set; }

    public virtual Klasse Klasse { get; set; } = null!;

    public virtual Lehrer Lehrer { get; set; } = null!;

    public virtual Schulzimmer Schulzimmer { get; set; } = null!;
}
