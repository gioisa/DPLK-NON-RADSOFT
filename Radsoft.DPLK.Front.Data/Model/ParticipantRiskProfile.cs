using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class ParticipantRiskProfile : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid ParticipantRiskProfileId { get; set; }
    public Guid ParticipantId { get; set; }
    public long? CoreParticipantRiskProfileId { get; set; }
    public long? CoreParticipantId { get; set; }
    public DateOnly Date { get; set; }
    public int? TotalScore { get; set; }
    public string ProfileName { get; set; }

    public virtual ICollection<ParticipantRiskProfileAnswer> ParticipantRiskProfileAnswer { get; set; } = new List<ParticipantRiskProfileAnswer>();
}
