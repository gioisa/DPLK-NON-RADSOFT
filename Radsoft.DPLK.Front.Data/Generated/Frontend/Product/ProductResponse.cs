using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ProductResponse
{
	public Guid ProductId { get; set; }
	public string Code { get; set; }
	public string ContributionType { get; set; }
	public long CoreProductId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Name { get; set; }
	public string ParticipantType { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

