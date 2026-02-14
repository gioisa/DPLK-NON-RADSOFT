using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class GroupParticipantMemberBeneficiary : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid GroupParticipantMemberBeneficiaryId { get; set; }
    public Guid GroupParticipantMemberId { get; set; }
    public long? CoreGroupParticipantMemberBeneficiaryId { get; set; }
    public long? CoreGroupParticipantMemberId { get; set; }
    public string Name { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string PlaceOfBirth { get; set; }
    public string IdNumber { get; set; }
    public string MvBeneficiaryRelation { get; set; }
    public bool? IsDeleted { get; set; }

    public virtual GroupParticipantMember GroupParticipantMember { get; set; }
}
