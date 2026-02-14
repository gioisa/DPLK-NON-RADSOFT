using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class PdpsettingDetailRequest
{
	public long? CorePdpsettingDetailId { get; set; }
	public long? CorePdpsettingId { get; set; }
	public string FieldName { get; set; }
	[Required]
	public Guid PdpsettingId { get; set; }
	public string Type { get; set; }
	public string Value { get; set; }
	public string ValueType { get; set; }

}

