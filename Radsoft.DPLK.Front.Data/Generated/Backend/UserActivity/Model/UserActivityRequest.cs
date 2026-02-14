using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class UserActivityRequest
{
	[Required]
	public string PagePath { get; set; }
	[Required]
	public Guid UserAccountId { get; set; }

}

