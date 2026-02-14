using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantResponse : IMapResponse<ParticipantResponse, Radsoft.DPLK.Front.Data.Model.Participant>
{
	public Guid ParticipantId { get; set; }
	public string CompanyName { get; set; }
	public long? CoreOrganizationId { get; set; }
	public long? CoreParticipantId { get; set; }
	public long? CoreProductId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateTime? DateOfBirth { get; set; }
	public string DocumentNo { get; set; }
	public DateTime? EffectiveWorkingDate { get; set; }
	public string Email { get; set; }
	public string IdCardNumber { get; set; }
	public string MobilePhone { get; set; }
	public string MothersMaidenName { get; set; }
	public string MvGender { get; set; }
	public string MvGrade { get; set; }
	public string MvIdCardType { get; set; }
	public string MvMaritalStatus { get; set; }
	public string MvOccupation { get; set; }
	public string MvOccupationOther { get; set; }
	public string MvOccupationStatus { get; set; }
	public string MvOccupationStatusOther { get; set; }
	public string MvPlaceOfBirthProvince { get; set; }
	public string MvPosition { get; set; }
	public string MvReligion { get; set; }
	public string Name { get; set; }
	public string NameAlias { get; set; }
	public string ParticipantStatus { get; set; }
	public string PlaceOfBirth { get; set; }
	public string Tin { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.Participant, ParticipantResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

