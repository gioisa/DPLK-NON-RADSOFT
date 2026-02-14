using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class RepositoryResponse
{
	public Guid RepositoryId { get; set; }
	public string Base64 { get; set; }
	public string Code { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Description { get; set; }
	public string Extension { get; set; }
	public string FileName { get; set; }
	public string MimeType { get; set; }
	public string Modul { get; set; }
	public Guid? ModulId { get; set; }

}

