using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class UserAccountResponse : IMapResponse<UserAccountResponse, Radsoft.DPLK.Front.Data.Model.UserAccount>
{
	public Guid UserAccountId { get; set; }
	public int AccessFailedCount { get; set; }
	public bool Active { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Email { get; set; }
	public bool Locked { get; set; }
	public string PasswordHash { get; set; }
	public int Role { get; set; }
	public Guid? Token { get; set; }
	public DateTime? TokenExpired { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.UserAccount, UserAccountResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

