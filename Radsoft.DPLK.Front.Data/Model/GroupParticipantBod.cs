using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class GroupParticipantBod : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid GroupParticipantBodId { get; set; }
    public Guid GroupParticipantId { get; set; }
    public long? CoreGroupParticipantBodId { get; set; }
    public long? CoreGroupParticipantId { get; set; }
    public string Name { get; set; }
    public string MvCitizenship { get; set; }
    public string Title { get; set; }
    public bool? IsDeleted { get; set; }
}
