using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class UserRegistrationResponse
{
	public Guid UserRegistrationId { get; set; }
	public string CompanyName { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Email { get; set; }
	public string FullName { get; set; }
	public string ParticipantType { get; set; }
	public string PhoneNumber { get; set; }
	public string Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

