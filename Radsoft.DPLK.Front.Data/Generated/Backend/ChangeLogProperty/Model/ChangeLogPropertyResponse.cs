using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ChangeLogPropertyResponse : IMapResponse<ChangeLogPropertyResponse, Radsoft.DPLK.Front.Data.Model.ChangeLogProperty>
{
	public Guid ChangeLogPropertyId { get; set; }
	public Guid ChangeLogId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string NewValue { get; set; }
	public string OldValue { get; set; }
	public string Property { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.ChangeLogProperty, ChangeLogPropertyResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

