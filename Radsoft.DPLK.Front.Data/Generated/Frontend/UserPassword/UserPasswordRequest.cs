using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class UserPasswordRequest
{
	[Required]
	public string PasswordHash { get; set; }
	[Required]
	public Guid UserAccountId { get; set; }

}

