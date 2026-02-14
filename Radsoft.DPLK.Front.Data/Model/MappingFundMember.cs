using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class MappingFundMember : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid MappingFundMemberId { get; set; }
    public Guid MappingFundId { get; set; }
    public long? CoreGroupParticipantMemberId { get; set; }
    public DateOnly? EffectiveDate { get; set; }
    public string Status { get; set; }

    public virtual MappingFund MappingFund { get; set; }
    public virtual ICollection<MappingFundMemberItem> MappingFundMemberItem { get; set; } = new List<MappingFundMemberItem>();
}
