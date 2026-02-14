using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ActuarialRequest
{
	[Required]
	public long CoreActuarialId { get; set; }
	public int? Month { get; set; }
	public string MvActuarialParticipantType { get; set; }
	public string MvActuarialType { get; set; }
	public string Status { get; set; }
	public decimal? Value { get; set; }
	public int? Year { get; set; }

}

