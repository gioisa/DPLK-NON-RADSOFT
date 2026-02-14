using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupParticipantMemberResponse : IMapResponse<GroupParticipantMemberResponse, Radsoft.DPLK.Front.Data.Model.GroupParticipantMember>
{
	public Guid GroupParticipantMemberId { get; set; }
	public string AddressLine1 { get; set; }
	public string BankAccountName { get; set; }
	public string BankAccountNumber { get; set; }
	public long? CoreBankBranchId { get; set; }
	public long? CoreBankId { get; set; }
	public long? CoreGroupParticipantId { get; set; }
	public long? CoreGroupParticipantMemberId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateTime? DateOfBirth { get; set; }
	public string DocumentNo { get; set; }
	public DateOnly? EffectiveWorkingDate { get; set; }
	public string Email { get; set; }
	public Guid GroupParticipantId { get; set; }
	public string IdCardNumber { get; set; }
	public bool? IsRepresentative { get; set; }
	public bool? IsTerminated { get; set; }
	public string MobilePhone { get; set; }
	public string MvDistrict { get; set; }
	public string MvGender { get; set; }
	public string MvGrade { get; set; }
	public string MvMunicipal { get; set; }
	public string MvPosition { get; set; }
	public string MvProvince { get; set; }
	public string MvUrbanVillage { get; set; }
	public string Name { get; set; }
	public string Nip { get; set; }
	public string ParticipantStatus { get; set; }
	public int? PensionAge { get; set; }
	public string PlaceOfBirth { get; set; }
	public string Rt { get; set; }
	public string Rw { get; set; }
	public string Status { get; set; }
	public string Tin { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public string ZipCode { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupParticipantMember, GroupParticipantMemberResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

