using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class ParticipantRiskProfileAnswer : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid ParticipantRiskProfileAnswerId { get; set; }
    public Guid ParticipantRiskProfileId { get; set; }
    public long? CoreParticipantRiskProfileAnswerId { get; set; }
    public long? CoreParticipantRiskProfileId { get; set; }
    public long? CoreRiskProfileQuestionId { get; set; }
    public string RiskProfileQuestionText { get; set; }
    public long? CoreRiskProfileAnswerId { get; set; }
    public string RiskProfileAnwserText { get; set; }
    public int? Score { get; set; }

    public virtual ParticipantRiskProfile ParticipantRiskProfile { get; set; }
}
