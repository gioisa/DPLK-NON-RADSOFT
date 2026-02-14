using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class GroupParticipantPic : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid GroupParticipantPicId { get; set; }
    public Guid GroupParticipantId { get; set; }
    public long? CoreGroupParticipantPicId { get; set; }
    public long? CoreGroupParticipantId { get; set; }
    public string Nip { get; set; }
    public string Name { get; set; }
    public string Title { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public bool? IsDeleted { get; set; }
}
