using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class UserPasswordRequest
{
	[Required]
	public string PasswordHash { get; set; }
	[Required]
	public Guid UserAccountId { get; set; }

}

