using System;
using System.Collections.Generic;

namespace Stundenplan_BZT.Models;

public partial class Schulzimmer
{
    public int SchulzimmerId { get; set; }

    public string ZimmerCode { get; set; } = null!;

    public virtual ICollection<StundenplanEintrag> StundenplanEintrags { get; set; } = new List<StundenplanEintrag>();
}
