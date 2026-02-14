using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupParticipantShareholderResponse : IMapResponse<GroupParticipantShareholderResponse, Radsoft.DPLK.Front.Data.Model.GroupParticipantShareholder>
{
	public Guid GroupParticipantShareholderId { get; set; }
	public long? CoreGroupParticipantId { get; set; }
	public long? CoreGroupParticipantShareholderId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid GroupParticipantId { get; set; }
	public bool? IsDeleted { get; set; }
	public string Name { get; set; }
	public int? SharesPct { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupParticipantShareholder, GroupParticipantShareholderResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

