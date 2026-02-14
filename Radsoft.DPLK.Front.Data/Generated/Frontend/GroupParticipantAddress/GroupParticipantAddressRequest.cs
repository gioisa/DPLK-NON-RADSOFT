using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantAddressRequest
{
	public string AddressLine1 { get; set; }
	public string AddressLine2 { get; set; }
	public string AddressLine3 { get; set; }
	public long? CoreGroupParticipantAddressId { get; set; }
	public long? CoreGroupParticipantId { get; set; }
	public string Fax { get; set; }
	[Required]
	public Guid GroupParticipantId { get; set; }
	public string MvAddressType { get; set; }
	public string MvDistrict { get; set; }
	public string MvMunicipal { get; set; }
	public string MvProvince { get; set; }
	public string MvUrbanVillage { get; set; }
	public string Phone { get; set; }
	public string Rt { get; set; }
	public string Rw { get; set; }
	public string ZipCode { get; set; }

}

