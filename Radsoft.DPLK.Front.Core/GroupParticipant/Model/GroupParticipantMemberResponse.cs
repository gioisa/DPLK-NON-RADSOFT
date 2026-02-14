namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupParticipantMemberResponse : IMapResponse<GroupParticipantMemberResponse, Radsoft.DPLK.Front.Data.Model.GroupParticipantMember>
{
	public Guid Id { get; set; }
	public string AddressLine1 { get; set; }
	public string BankAccountName { get; set; }
	public string BankAccountNumber { get; set; }
	public long? CoreBankId { get; set; }
    public string BankName { get; set; }
    public long? CoreBankBranchId { get; set; }
    public string BankBranchName { get; set; }
    public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid GroupParticipantId { get; set; }
	public DateTime? DateOfBirth { get; set; }
    public DateTime? EffectiveWorkingDate { get; set; }
    public string DocumentNo { get; set; }
	public string Email { get; set; }
	public long? CoreGroupParticipantId { get; set; }
	public long? CoreGroupParticipantMemberId { get; set; }
    public long? CoreOrganizationId {  get; set; }
	public string IdCardNumber { get; set; }
	public bool? IsTerminated { get; set; }
    public bool? IsRepresentative { get; set; }
    public string MobilePhone { get; set; }
    public MasterValueReferenceModel Gender { get; set; }
    public MasterValueReferenceModel Province { get; set; }
    public MasterValueReferenceModel Municipal { get; set; }
    public MasterValueReferenceModel District { get; set; }
    public MasterValueReferenceModel UrbanVillage { get; set; }
    public MasterValueReferenceModel Grade { get; set; }
    public MasterValueReferenceModel Position { get; set; }
    public string Name { get; set; }
	public string Nip { get; set; }
	public int? PensionAge { get; set; }
	public string PlaceOfBirth { get; set; }
	public string Rt { get; set; }
	public string Rw { get; set; }
    public StatusApproval Status { get; set; }
    public ParticipantStatus ParticipantStatus { get; set; }
    public string Tin { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public string ZipCode { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupParticipantMember, GroupParticipantMemberResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.GroupParticipantMemberId))
            .ForMember(d => d.EffectiveWorkingDate, opt => opt.MapFrom(s => s.EffectiveWorkingDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)))
            .ForMember(d => d.ParticipantStatus, opt => opt.MapFrom(s => SetParticipantStatus(s.ParticipantStatus)));
    }

    private StatusApproval SetStatus(string status)
    {
        if (Enum.TryParse(status, true, out StatusApproval result))
            return result;
        return StatusApproval.None;
    }

    private ParticipantStatus SetParticipantStatus(string participantStatus)
    {
        if (Enum.TryParse(participantStatus, true, out ParticipantStatus result))
            return result;
        return ParticipantStatus.None;
    }
}

public class GroupParticipantMemberMiniInfoResponse
{
    public string DocumentNo { get; set; }
    public string Name { get; set; }
    public string Nip { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string CompanyName { get; set; }
    public string CompanyAddress { get; set; }
}