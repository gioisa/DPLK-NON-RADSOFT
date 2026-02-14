using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class UserActivityResponse : IMapResponse<UserActivityResponse, Radsoft.DPLK.Front.Data.Model.UserActivity>
{
	public Guid UserActivityId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string PagePath { get; set; }
	public Guid UserAccountId { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.UserActivity, UserActivityResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

