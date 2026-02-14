using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class RiskProfileQuestionResponse
{
	public long RiskProfileQuestionId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public int? Ordinal { get; set; }
	public string Question { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

