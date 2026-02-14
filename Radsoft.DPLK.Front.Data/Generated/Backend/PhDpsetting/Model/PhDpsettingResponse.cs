using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class PhDpsettingResponse : IMapResponse<PhDpsettingResponse, Radsoft.DPLK.Front.Data.Model.PhDpsetting>
{
	public Guid PhDpsettingId { get; set; }
	public decimal? BasicSalary { get; set; }
	public long? CoreOrganizationId { get; set; }
	public long? CorePhDpsettingId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string MvGrade { get; set; }
	public string MvPosition { get; set; }
	public decimal? Phdp { get; set; }
	public string Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.PhDpsetting, PhDpsettingResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

