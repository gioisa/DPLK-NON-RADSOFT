using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class GroupParticipantMemberRiskProfile : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid GroupParticipantMemberRiskProfileId { get; set; }
    public Guid GroupParticipantMemberId { get; set; }
    public long? CoreGroupParticipantMemberRiskProfileId { get; set; }
    public long? CoreGroupParticipantMemberId { get; set; }
    public DateOnly Date { get; set; }
    public int? TotalScore { get; set; }
    public string ProfileName { get; set; }

    public virtual GroupParticipantMember GroupParticipantMember { get; set; }
    public virtual ICollection<GroupParticipantMemberRiskProfileAnswer> GroupParticipantMemberRiskProfileAnswer { get; set; } = new List<GroupParticipantMemberRiskProfileAnswer>();
}
