using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class RepositoryRequest
{
	[Required]
	public string Base64 { get; set; }
	[Required]
	public string Code { get; set; }
	public string Description { get; set; }
	[Required]
	public string Extension { get; set; }
	[Required]
	public string FileName { get; set; }
	[Required]
	public string MimeType { get; set; }
	[Required]
	public string Modul { get; set; }
	public Guid? ModulId { get; set; }

}

