using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class RiskProfileAnswer : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public long RiskProfileAnswerId { get; set; }
    public long RiskProfileQuestionId { get; set; }
    public string Answer { get; set; }
    public string Description { get; set; }
    public int Score { get; set; }
    public int? Ordinal { get; set; }

    public virtual RiskProfileQuestion RiskProfileQuestion { get; set; }
}
