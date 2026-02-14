using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class RiskProfileQuestion : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public long RiskProfileQuestionId { get; set; }
    public string Question { get; set; }
    public int? Ordinal { get; set; }

    public virtual ICollection<RiskProfileAnswer> RiskProfileAnswer { get; set; } = new List<RiskProfileAnswer>();
}
