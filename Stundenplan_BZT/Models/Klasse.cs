using System;
using System.Collections.Generic;

namespace Stundenplan_BZT.Models;

public partial class Klasse
{
    public int KlasseId { get; set; }

    public string KlassenCode { get; set; } = null!;

    public virtual ICollection<StundenplanEintrag> StundenplanEintrags { get; set; } = new List<StundenplanEintrag>();
}
