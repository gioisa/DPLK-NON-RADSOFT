using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class MappingFund : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid MappingFundId { get; set; }
    public string ParticipantType { get; set; }
    public long? CoreParticipantId { get; set; }
    public DateOnly? EffectiveDate { get; set; }
    public string MvRiskAppetite { get; set; }

    public virtual ICollection<MappingFundItem> MappingFundItem { get; set; } = new List<MappingFundItem>();
    public virtual ICollection<MappingFundMember> MappingFundMember { get; set; } = new List<MappingFundMember>();
}
