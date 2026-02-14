using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class InvestmentTransferRequest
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
	public DateOnly? FormDate { get; set; }
	public string IdCardNumber { get; set; }
	public string MobilePhone { get; set; }
	public string MothersMaidenName { get; set; }
	public string MvAddressType { get; set; }
	public string MvDistrict { get; set; }
	public string MvGender { get; set; }
	public string MvMunicipal { get; set; }
	public string MvPlaceOfBirthProvince { get; set; }
	public string MvProvince { get; set; }
	public string MvReligion { get; set; }
	public string MvUrbanVillage { get; set; }
	public string Name { get; set; }
	public string ParticipantDocumentNo { get; set; }
	public Guid? ParticipantId { get; set; }
	public string ParticipantType { get; set; }
	public DateOnly? PaymentDate { get; set; }
	public string PlaceOfBirth { get; set; }
	public string Rt { get; set; }
	public string Rw { get; set; }
	public string Status { get; set; }
	public decimal? TransferFeeAmount { get; set; }
	public string TransferValueBaseType { get; set; }
	public string ZipCode { get; set; }

}

