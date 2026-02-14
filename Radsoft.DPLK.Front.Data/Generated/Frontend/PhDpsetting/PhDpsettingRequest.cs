using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class PhDpsettingRequest
{
	public decimal? BasicSalary { get; set; }
	public long? CoreOrganizationId { get; set; }
	public long? CorePhDpsettingId { get; set; }
	public string MvGrade { get; set; }
	public string MvPosition { get; set; }
	public decimal? Phdp { get; set; }
	public string Status { get; set; }

}

