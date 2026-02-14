using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantRequest : IMapRequest<Radsoft.DPLK.Front.Data.Model.Participant, ParticipantRequest>
{
	public string CompanyName { get; set; }
	public DateTime? DateOfBirth { get; set; }
	public DateTime? EffectiveWorkingDate { get; set; }
	public string Email { get; set; }
	public string IdCardNumber { get; set; }
	public string MobilePhone { get; set; }
	public string MothersMaidenName { get; set; }
	public string GenderCode { get; set; }
	public string IdCardTypeCode { get; set; }
	public string MaritalStatusCode { get; set; }
	public string OccupationCode { get; set; }
	public string OccupationOther { get; set; }
	public string OccupationStatusCode { get; set; }
	public string OccupationStatusOther { get; set; }
	public string PlaceOfBirthProvinceCode { get; set; }
	public string ReligionCode { get; set; }
	[Required]
	public string Name { get; set; }
	public string NameAlias { get; set; }
	public string PlaceOfBirth { get; set; }
	public long? CoreProductId { get; set; }
	public string Tin { get; set; }

    public void Mapping(IMappingExpression<ParticipantRequest, Data.Model.Participant> map)
    {
        map.ForMember(d => d.MvGender, opt => opt.MapFrom(s => s.GenderCode))
            .ForMember(d => d.MvIdCardType, opt => opt.MapFrom(s => s.IdCardTypeCode))
            .ForMember(d => d.MvMaritalStatus, opt => opt.MapFrom(s => s.MaritalStatusCode))
            .ForMember(d => d.MvOccupation, opt => opt.MapFrom(s => s.OccupationCode))
            .ForMember(d => d.MvOccupationOther, opt => opt.MapFrom(s => s.OccupationOther))
            .ForMember(d => d.MvOccupationStatus, opt => opt.MapFrom(s => s.OccupationStatusCode))
            .ForMember(d => d.MvOccupationStatusOther, opt => opt.MapFrom(s => s.OccupationStatusOther))
            .ForMember(d => d.MvPlaceOfBirthProvince, opt => opt.MapFrom(s => s.PlaceOfBirthProvinceCode))
            .ForMember(d => d.MvReligion, opt => opt.MapFrom(s => s.ReligionCode));
    }
}

public class GetParticipantMiniInfoRequest : IRequest<ObjectResponse<ParticipantMiniInfoResponse>>
{
    public long ParticipantId { get; set; }
}