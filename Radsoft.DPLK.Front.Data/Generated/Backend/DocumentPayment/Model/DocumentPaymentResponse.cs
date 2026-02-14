using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class DocumentPaymentResponse : IMapResponse<DocumentPaymentResponse, Radsoft.DPLK.Front.Data.Model.DocumentPayment>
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


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.DocumentPayment, DocumentPaymentResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

