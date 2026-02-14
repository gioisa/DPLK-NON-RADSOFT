using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class GroupParticipantMember : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid GroupParticipantMemberId { get; set; }
    public Guid GroupParticipantId { get; set; }
    public long? CoreGroupParticipantMemberId { get; set; }
    public long? CoreGroupParticipantId { get; set; }
    public string ParticipantStatus { get; set; }
    public string DocumentNo { get; set; }
    public string Nip { get; set; }
    public string Name { get; set; }
    public int? PensionAge { get; set; }
    public string IdCardNumber { get; set; }
    public string Tin { get; set; }
    public string MvGender { get; set; }
    public string PlaceOfBirth { get; set; }
    public string AddressLine1 { get; set; }
    public string Rt { get; set; }
    public string Rw { get; set; }
    public string MvUrbanVillage { get; set; }
    public string MvDistrict { get; set; }
    public string MvMunicipal { get; set; }
    public string MvProvince { get; set; }
    public string ZipCode { get; set; }
    public string Email { get; set; }
    public string MobilePhone { get; set; }
    public long? CoreBankId { get; set; }
    public long? CoreBankBranchId { get; set; }
    public string BankAccountName { get; set; }
    public string BankAccountNumber { get; set; }
    public string MvGrade { get; set; }
    public string MvPosition { get; set; }
    public string Status { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public DateOnly? EffectiveWorkingDate { get; set; }
    public bool? IsRepresentative { get; set; }
    public bool? IsTerminated { get; set; }

    public virtual ICollection<GroupContributionMember> GroupContributionMember { get; set; } = new List<GroupContributionMember>();
    public virtual ICollection<GroupParticipantMemberBeneficiary> GroupParticipantMemberBeneficiary { get; set; } = new List<GroupParticipantMemberBeneficiary>();
    public virtual ICollection<GroupParticipantMemberRiskProfile> GroupParticipantMemberRiskProfile { get; set; } = new List<GroupParticipantMemberRiskProfile>();
}
