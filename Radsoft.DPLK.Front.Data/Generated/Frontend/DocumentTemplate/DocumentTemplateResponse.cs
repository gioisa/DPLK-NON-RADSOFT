using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class DocumentTemplateResponse
{
	public Guid DocumentTemplateId { get; set; }
	public bool Active { get; set; }
	public string Code { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Subject { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public string Value { get; set; }

}

