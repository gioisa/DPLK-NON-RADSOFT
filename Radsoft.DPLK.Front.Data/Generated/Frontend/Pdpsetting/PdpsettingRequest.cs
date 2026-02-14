using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class PdpsettingRequest
{
	public long? CoreOrganizationId { get; set; }
	public long? CorePdpsettingId { get; set; }
	public DateOnly? EffectiveDate { get; set; }
	public string Status { get; set; }

}

