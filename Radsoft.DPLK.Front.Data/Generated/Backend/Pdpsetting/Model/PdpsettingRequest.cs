using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class PdpsettingRequest
{
	public long? CoreOrganizationId { get; set; }
	public long? CorePdpsettingId { get; set; }
	public DateOnly? EffectiveDate { get; set; }
	public string Status { get; set; }

}

