using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class DocumentPaymentRequest
{
	[Required]
	public bool Active { get; set; }
	[Required]
	public string Code { get; set; }
	[Required]
	public long CoreProductId { get; set; }
	[Required]
	public string Description { get; set; }
	[Required]
	public string FileExtension { get; set; }
	[Required]
	public long FileMaxSize { get; set; }
	[Required]
	public bool IsMandatory { get; set; }
	[Required]
	public string MasterValueCode { get; set; }
	[Required]
	public string MasterValueText { get; set; }
	[Required]
	public int Sort { get; set; }
	[Required]
	public string Title { get; set; }
	[Required]
	public string Type { get; set; }

}

