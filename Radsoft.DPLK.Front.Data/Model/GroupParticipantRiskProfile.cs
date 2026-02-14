using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class GroupParticipantRiskProfile : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid GroupParticipantRiskProfileId { get; set; }
    public Guid GroupParticipantId { get; set; }
    public long? CoreGroupParticipantRiskProfileId { get; set; }
    public long? CoreGroupParticipantId { get; set; }
    public DateOnly Date { get; set; }
    public int? TotalScore { get; set; }
    public string ProfileName { get; set; }

    public virtual ICollection<GroupParticipantRiskProfileAnswer> GroupParticipantRiskProfileAnswer { get; set; } = new List<GroupParticipantRiskProfileAnswer>();
}
