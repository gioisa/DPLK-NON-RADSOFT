using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class UserAccountRequest
{
	[Required]
	public int AccessFailedCount { get; set; }
	[Required]
	public bool Active { get; set; }
	[Required]
	public string Email { get; set; }
	[Required]
	public bool Locked { get; set; }
	[Required]
	public string PasswordHash { get; set; }
	[Required]
	public int Role { get; set; }
	public Guid? Token { get; set; }
	public DateTime? TokenExpired { get; set; }

}

