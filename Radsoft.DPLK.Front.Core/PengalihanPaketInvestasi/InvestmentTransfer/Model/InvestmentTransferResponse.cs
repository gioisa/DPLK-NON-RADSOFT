namespace Radsoft.DPLK.Front.Core.Model;

public partial class InvestmentTransferResponse : IMapResponse<InvestmentTransferResponse, Radsoft.DPLK.Front.Data.Model.InvestmentTransfer>
{
	public Guid Id { get; set; }
	public string AddressLine1 { get; set; }
	public string AddressLine2 { get; set; }
	public string AddressLine3 { get; set; }
	public string AuthorizedOfficerName1 { get; set; }
	public string AuthorizedOfficerName2 { get; set; }
	public string AuthorizedOfficerName3 { get; set; }
	public string AuthorizedOfficerPosition1 { get; set; }
	public string AuthorizedOfficerPosition2 { get; set; }
	public string AuthorizedOfficerPosition3 { get; set; }
	public long? CoreParticipantId { get; set; }
	public long? CoreProductId { get; set; }
	public string ProductName { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateTime? DateOfBirth { get; set; }
	public string DocumentNo { get; set; }
	public string Email { get; set; }
	public DateTime? FormDate { get; set; }
	public string IdCardNumber { get; set; }
	public string MobilePhone { get; set; }
	public string MothersMaidenName { get; set; }
	public MasterValueReferenceModel AddressType { get; set; }
	public MasterValueReferenceModel District { get; set; }
	public MasterValueReferenceModel Gender { get; set; }
	public MasterValueReferenceModel Municipal { get; set; }
	public MasterValueReferenceModel PlaceOfBirthProvince { get; set; }
	public MasterValueReferenceModel Province { get; set; }
	public MasterValueReferenceModel Religion { get; set; }
	public MasterValueReferenceModel UrbanVillage { get; set; }
	public string Name { get; set; }
	public string ParticipantDocumentNo { get; set; }
	public Guid? ParticipantId { get; set; }
	public ParticipantType ParticipantType { get; set; }
	public DateTime? PaymentDate { get; set; }
	public string PlaceOfBirth { get; set; }
	public string Rt { get; set; }
	public string Rw { get; set; }
	public StatusApproval Status { get; set; }
	public decimal? TransferFeeAmount { get; set; }
	public string TransferValueBaseType { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public string ZipCode { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer, InvestmentTransferResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.InvestmentTransferId))
            .ForMember(d => d.FormDate, opt => opt.MapFrom(s => s.FormDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(d => d.PaymentDate, opt => opt.MapFrom(s => s.PaymentDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)));
    }

    private StatusApproval SetStatus(string status)
    {
        if (Enum.TryParse(status, true, out StatusApproval result))
            return result;
        return StatusApproval.None;
    }
}

