using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupParticipantPicResponse : IMapResponse<GroupParticipantPicResponse, Radsoft.DPLK.Front.Data.Model.GroupParticipantPic>
{
	public Guid GroupParticipantPicId { get; set; }
	public long? CoreGroupParticipantId { get; set; }
	public long? CoreGroupParticipantPicId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Email { get; set; }
	public Guid GroupParticipantId { get; set; }
	public bool? IsDeleted { get; set; }
	public string Name { get; set; }
	public string Nip { get; set; }
	public string Phone { get; set; }
	public string Title { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupParticipantPic, GroupParticipantPicResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

