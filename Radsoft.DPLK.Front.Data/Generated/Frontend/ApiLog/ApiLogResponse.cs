using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ApiLogResponse
{
	public Guid ApiLogId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string EndPoint { get; set; }
	public byte[] Request { get; set; }
	public byte[] Response { get; set; }
	public Guid UserAccountId { get; set; }

}

