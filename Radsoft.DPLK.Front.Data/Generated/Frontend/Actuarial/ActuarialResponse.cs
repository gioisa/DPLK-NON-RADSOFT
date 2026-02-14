using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ActuarialResponse
{
	public Guid ActuarialId { get; set; }
	public long CoreActuarialId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public int? Month { get; set; }
	public string MvActuarialParticipantType { get; set; }
	public string MvActuarialType { get; set; }
	public string Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public decimal? Value { get; set; }
	public int? Year { get; set; }

}

