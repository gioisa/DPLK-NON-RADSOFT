using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class PhDpsettingResponse
{
	public Guid PhDpsettingId { get; set; }
	public decimal? BasicSalary { get; set; }
	public long? CoreOrganizationId { get; set; }
	public long? CorePhDpsettingId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string MvGrade { get; set; }
	public string MvPosition { get; set; }
	public decimal? Phdp { get; set; }
	public string Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

