namespace Radsoft.DPLK.Front.Core.Model;

public partial class InvestmentTransferRequest
{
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
	public DateTime? DateOfBirth { get; set; }
	public string DocumentNo { get; set; }
	public string Email { get; set; }
	public DateTime? FormDate { get; set; }
	public string IdCardNumber { get; set; }
	public string MobilePhone { get; set; }
	public string MothersMaidenName { get; set; }
	public string AddressTypeCode { get; set; }
	public string DistrictCode { get; set; }
	public string GenderCode { get; set; }
	public string MunicipalCode { get; set; }
	public string PlaceOfBirthProvinceCode { get; set; }
	public string ProvinceCode { get; set; }
	public string ReligionCode { get; set; }
	public string UrbanVillageCode { get; set; }
	public string Name { get; set; }
	public string ParticipantDocumentNo { get; set; }
	public Guid? ParticipantId { get; set; }
	public ParticipantType ParticipantType { get; set; }
	public DateTime? PaymentDate { get; set; }
	public string PlaceOfBirth { get; set; }
	public string Rt { get; set; }
	public string Rw { get; set; }
	public decimal? TransferFeeAmount { get; set; }
	public string TransferValueBaseType { get; set; }
	public string ZipCode { get; set; }
    public List<InvestmentTransferItemRequest> Items { get; set; } = new();

}

