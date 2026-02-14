using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ChangeLogPropertyRequest
{
	[Required]
	public Guid ChangeLogId { get; set; }
	[Required]
	public string NewValue { get; set; }
	public string OldValue { get; set; }
	[Required]
	public string Property { get; set; }

}

