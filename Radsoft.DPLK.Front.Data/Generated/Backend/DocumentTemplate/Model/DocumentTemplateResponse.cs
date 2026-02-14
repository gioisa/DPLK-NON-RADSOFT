using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class DocumentTemplateResponse : IMapResponse<DocumentTemplateResponse, Radsoft.DPLK.Front.Data.Model.DocumentTemplate>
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


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.DocumentTemplate, DocumentTemplateResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

