using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class MapUserAccountParticipant : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid MapUserAccountParticipantId { get; set; }
    public Guid UserAccountId { get; set; }
    public Guid? DataParticipantId { get; set; }
    public long? ParticipantId { get; set; }
    public long? ParticipantMemberId { get; set; }
    public string ParticipantType { get; set; }
    public bool IsPic { get; set; }
    public string StatusParticipant { get; set; }

    public virtual UserAccount UserAccount { get; set; }
}
