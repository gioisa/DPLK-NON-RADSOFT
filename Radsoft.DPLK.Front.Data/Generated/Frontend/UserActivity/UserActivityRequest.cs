using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class UserActivityRequest
{
	[Required]
	public string PagePath { get; set; }
	[Required]
	public Guid UserAccountId { get; set; }

}

