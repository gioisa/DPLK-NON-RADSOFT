using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ActuarialResponse : IMapResponse<ActuarialResponse, Radsoft.DPLK.Front.Data.Model.Actuarial>
{
	public Guid ActuarialId { get; set; }
	public long CoreActuarialId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public int? Month { get; set; }
	public string MvActuarialParticipantType { get; set; }
	public string MvActuarialType { get; set; }
	public string Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public decimal? Value { get; set; }
	public int? Year { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.Actuarial, ActuarialResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

