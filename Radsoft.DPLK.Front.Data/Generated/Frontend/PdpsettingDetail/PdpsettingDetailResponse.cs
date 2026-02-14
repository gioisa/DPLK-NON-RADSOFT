using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class PdpsettingDetailResponse
{
	public Guid PdpsettingDetailId { get; set; }
	public long? CorePdpsettingDetailId { get; set; }
	public long? CorePdpsettingId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string FieldName { get; set; }
	public Guid PdpsettingId { get; set; }
	public string Type { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public string Value { get; set; }
	public string ValueType { get; set; }

}

