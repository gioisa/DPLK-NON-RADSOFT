using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class RepositoryResponse : IMapResponse<RepositoryResponse, Radsoft.DPLK.Front.Data.Model.Repository>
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


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.Repository, RepositoryResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

