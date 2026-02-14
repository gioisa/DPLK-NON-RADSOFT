using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class UserActivityResponse
{
	public Guid UserActivityId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string PagePath { get; set; }
	public Guid UserAccountId { get; set; }

}

