using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class DocumentPaymentResponse
{
	public Guid DocumentPaymentId { get; set; }
	public bool Active { get; set; }
	public string Code { get; set; }
	public long CoreProductId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Description { get; set; }
	public string FileExtension { get; set; }
	public long FileMaxSize { get; set; }
	public bool IsMandatory { get; set; }
	public string MasterValueCode { get; set; }
	public string MasterValueText { get; set; }
	public int Sort { get; set; }
	public string Title { get; set; }
	public string Type { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

