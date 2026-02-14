using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ChangeLogResponse : IMapResponse<ChangeLogResponse, Radsoft.DPLK.Front.Data.Model.ChangeLog>
{
	public Guid ChangeLogId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string PrimaryKey { get; set; }
	public string TableName { get; set; }
	public string Type { get; set; }
	public Guid UserAccountId { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.ChangeLog, ChangeLogResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

