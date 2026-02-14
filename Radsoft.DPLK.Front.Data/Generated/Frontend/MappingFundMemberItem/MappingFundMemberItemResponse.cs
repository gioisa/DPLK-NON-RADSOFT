using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class MappingFundMemberItemResponse
{
	public Guid MappingFundMemberItemId { get; set; }
	public long? CoreFundId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid MappingFundMemberId { get; set; }
	public int? Persentase { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

