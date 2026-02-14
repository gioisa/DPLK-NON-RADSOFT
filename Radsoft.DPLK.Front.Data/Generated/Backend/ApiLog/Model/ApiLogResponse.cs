using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ApiLogResponse : IMapResponse<ApiLogResponse, Radsoft.DPLK.Front.Data.Model.ApiLog>
{
	public Guid ApiLogId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string EndPoint { get; set; }
	public byte[] Request { get; set; }
	public byte[] Response { get; set; }
	public Guid UserAccountId { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.ApiLog, ApiLogResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

