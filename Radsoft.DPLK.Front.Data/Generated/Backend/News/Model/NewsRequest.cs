using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class NewsRequest
{
	[Required]
	public string Content { get; set; }
	public DateTime? ExpiredAt { get; set; }
	[Required]
	public string Title { get; set; }

}

