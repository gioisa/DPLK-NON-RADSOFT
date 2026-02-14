using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class NewsRequest
{
	[Required]
	public string Content { get; set; }
	public DateTime? ExpiredAt { get; set; }
	[Required]
	public string Title { get; set; }

}

