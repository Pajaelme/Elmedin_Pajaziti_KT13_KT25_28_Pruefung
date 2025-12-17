using System;
using System.Collections.Generic;

namespace Stundenplan_BZT.Models;

public partial class Lehrer
{
    public int LehrerId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<StundenplanEintrag> StundenplanEintrags { get; set; } = new List<StundenplanEintrag>();
}
