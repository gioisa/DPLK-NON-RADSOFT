using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ChangeLogPropertyRequest
{
	[Required]
	public Guid ChangeLogId { get; set; }
	[Required]
	public string NewValue { get; set; }
	public string OldValue { get; set; }
	[Required]
	public string Property { get; set; }

}

