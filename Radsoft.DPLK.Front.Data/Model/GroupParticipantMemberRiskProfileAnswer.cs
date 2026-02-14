using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class GroupParticipantMemberRiskProfileAnswer : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid GroupParticipantMemberRiskProfileAnswerId { get; set; }
    public Guid GroupParticipantMemberRiskProfileId { get; set; }
    public long? CoreGroupParticipantMemberRiskProfileAnswerId { get; set; }
    public long? CoreGroupParticipantMemberRiskProfileId { get; set; }
    public long? CoreRiskProfileQuestionId { get; set; }
    public string RiskProfileQuestionText { get; set; }
    public long? CoreRiskProfileAnswerId { get; set; }
    public string RiskProfileAnwserText { get; set; }
    public int? Score { get; set; }

    public virtual GroupParticipantMemberRiskProfile GroupParticipantMemberRiskProfile { get; set; }
}
