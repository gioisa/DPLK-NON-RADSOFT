using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ChangeLogPropertyResponse
{
	public Guid ChangeLogPropertyId { get; set; }
	public Guid ChangeLogId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string NewValue { get; set; }
	public string OldValue { get; set; }
	public string Property { get; set; }

}

