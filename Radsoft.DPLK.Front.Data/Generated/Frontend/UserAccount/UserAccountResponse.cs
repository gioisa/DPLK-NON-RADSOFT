using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class UserAccountResponse
{
	public Guid UserAccountId { get; set; }
	public int AccessFailedCount { get; set; }
	public bool Active { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Email { get; set; }
	public bool Locked { get; set; }
	public string PasswordHash { get; set; }
	public int Role { get; set; }
	public Guid? Token { get; set; }
	public DateTime? TokenExpired { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

