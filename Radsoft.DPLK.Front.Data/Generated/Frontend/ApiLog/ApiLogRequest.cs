using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ApiLogRequest
{
	[Required]
	public string EndPoint { get; set; }
	[Required]
	public byte[] Request { get; set; }
	[Required]
	public byte[] Response { get; set; }
	[Required]
	public Guid UserAccountId { get; set; }

}

