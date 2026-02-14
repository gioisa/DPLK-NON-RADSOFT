using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class UserPasswordResponse
{
	public Guid UserPasswordId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string PasswordHash { get; set; }
	public Guid UserAccountId { get; set; }

}

