using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class OrganizationRequest
{
	[Required]
	public long CoreOrganizationId { get; set; }
	public long? CoreOrganizationParentId { get; set; }
	public string Email { get; set; }
	public DateOnly? EstDate { get; set; }
	public string EstDeedNo { get; set; }
	[Required]
	public int Level { get; set; }
	public string LicenseNo { get; set; }
	public string MvCompanyAsset { get; set; }
	[Required]
	public string MvOrganizationType { get; set; }
	public string MvTypeOfEntity { get; set; }
	public string NotaryName { get; set; }
	[Required]
	public string OrganizationName { get; set; }
	public string Status { get; set; }
	public string TypeOfEntityOther { get; set; }

}

