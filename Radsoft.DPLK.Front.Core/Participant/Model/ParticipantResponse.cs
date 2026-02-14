namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantResponse: IMapResponse<ParticipantResponse, Radsoft.DPLK.Front.Data.Model.Participant>
{
	public Guid Id { get; set; }
	public string CompanyName { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateTime? DateOfBirth { get; set; }
	public string DocumentNo { get; set; }
	public DateTime? EffectiveWorkingDate { get; set; }
	public string Email { get; set; }
	public string IdCardNumber { get; set; }
	public string MobilePhone { get; set; }
	public string MothersMaidenName { get; set; }
	public MasterValueReferenceModel Gender { get; set; }
	public MasterValueReferenceModel IdCardType { get; set; }
	public MasterValueReferenceModel MaritalStatus { get; set; }
	public MasterValueReferenceModel Occupation { get; set; }
	public MasterValueReferenceModel Grade { get; set; }
	public MasterValueReferenceModel Position { get; set; }
	public string OccupationOther { get; set; }
	public MasterValueReferenceModel OccupationStatus { get; set; }
	public string OccupationStatusOther { get; set; }
	public MasterValueReferenceModel PlaceOfBirthProvince { get; set; }
	public MasterValueReferenceModel Religion { get; set; }
	public string Name { get; set; }
	public string NameAlias { get; set; }
	public long? CoreParticipantId { get; set; }
	public string PlaceOfBirth { get; set; }
	public long? CoreProductId { get; set; }
    public string ProductCode { get; set; }
    public string ProductName { get; set; }
    public long? CoreOrganizationId { get; set; }
    public string OrganizationName { get; set; }
    public string Tin { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.Participant, ParticipantResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.ParticipantId));
    }
}

public class ParticipantMiniInfoResponse
{
    public string Name { get; set; }
    public string DocumentNo { get; set; }
    public string IdCardNumber { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string RiskProfileName { get; set; }
}