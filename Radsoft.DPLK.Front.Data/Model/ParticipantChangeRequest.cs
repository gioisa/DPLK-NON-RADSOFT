using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class ParticipantChangeRequest : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid ParticipantChangeRequestId { get; set; }
    public string ParticipantType { get; set; }
    public Guid ParticipantId { get; set; }
    public long CoreParticipantId { get; set; }
    public byte[] DataChange { get; set; }
    public string NotesApproval { get; set; }
    public string Status { get; set; }
}
