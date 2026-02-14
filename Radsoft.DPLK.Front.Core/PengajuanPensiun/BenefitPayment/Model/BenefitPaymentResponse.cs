namespace Radsoft.DPLK.Front.Core.Model;

public partial class BenefitPaymentResponse : IMapResponse<BenefitPaymentResponse, Radsoft.DPLK.Front.Data.Model.BenefitPayment>
{
	public Guid Id { get; set; }
	public string AddressLine { get; set; }
	public long? CoreParticipantId { get; set; }
    public string ParticipantName { get; set; }
	public long? CoreProductId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string District { get; set; }
	public DateTime? EffectiveWorkingDate { get; set; }
	public string Email { get; set; }
	public string EmployerName { get; set; }
	public DateTime? FormDate { get; set; }
	public string MobilePhone { get; set; }
	public string Municipal { get; set; }
	public MasterValueReferenceModel ActuarialParticipantType { get; set; }
	public MasterValueReferenceModel PensionBenefitType { get; set; }
	public string Name { get; set; }
	public ParticipantType ParticipantType { get; set; }
	public string PreviousRetirementType { get; set; }
	public string Province { get; set; }
	public DateTime? RetirementDecreeDate { get; set; }
	public string RetirementDecreeNumber { get; set; }
	public string Rt { get; set; }
	public string Rw { get; set; }
	public string Tin { get; set; }
	public DateTime? TransactionDate { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public string UrbanVillage { get; set; }
	public int? YearsOfService { get; set; }
	public string ZipCode { get; set; }
    public string DocumentNo { get; set; }
    public StatusApproval Status { get; set; }

    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.BenefitPayment, BenefitPaymentResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.BenefitPaymentId))
            .ForMember(d => d.ParticipantType, opt => opt.MapFrom(s => SetParticipantType(s.ParticipantType)))
            .ForMember(d => d.EffectiveWorkingDate, opt => opt.MapFrom(s => s.EffectiveWorkingDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(d => d.FormDate, opt => opt.MapFrom(s => s.FormDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(d => d.RetirementDecreeDate, opt => opt.MapFrom(s => s.RetirementDecreeDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(d => d.TransactionDate, opt => opt.MapFrom(s => s.TransactionDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)));
    }

    private ParticipantType SetParticipantType(string participantType)
    {
        if (Enum.TryParse(participantType, true, out ParticipantType result))
            return result;
        return ParticipantType.None;
    }

    private StatusApproval SetStatus(string status)
    {
        if (Enum.TryParse(status, true, out StatusApproval result))
            return result;
        return StatusApproval.None;
    }
}

