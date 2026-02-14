using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ChangeLogResponse
{
	public Guid ChangeLogId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string PrimaryKey { get; set; }
	public string TableName { get; set; }
	public string Type { get; set; }
	public Guid UserAccountId { get; set; }

}

