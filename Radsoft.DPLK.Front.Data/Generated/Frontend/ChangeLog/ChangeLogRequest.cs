using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ChangeLogRequest
{
	[Required]
	public string PrimaryKey { get; set; }
	[Required]
	public string TableName { get; set; }
	[Required]
	public string Type { get; set; }
	[Required]
	public Guid UserAccountId { get; set; }

}

