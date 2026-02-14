using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class DocumentTemplateRequest
{
	[Required]
	public bool Active { get; set; }
	[Required]
	public string Code { get; set; }
	[Required]
	public string Subject { get; set; }
	[Required]
	public string Value { get; set; }

}

