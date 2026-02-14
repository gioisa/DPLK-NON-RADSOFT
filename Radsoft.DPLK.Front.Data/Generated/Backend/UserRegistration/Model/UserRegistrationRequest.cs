using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class UserRegistrationRequest
{
	public string CompanyName { get; set; }
	[Required]
	public string Email { get; set; }
	public string FullName { get; set; }
	[Required]
	public string ParticipantType { get; set; }
	public string PhoneNumber { get; set; }
	[Required]
	public string Status { get; set; }

}

