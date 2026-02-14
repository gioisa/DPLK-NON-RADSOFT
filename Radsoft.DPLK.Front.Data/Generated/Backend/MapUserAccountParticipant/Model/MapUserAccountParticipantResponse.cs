using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class MapUserAccountParticipantResponse : IMapResponse<MapUserAccountParticipantResponse, Radsoft.DPLK.Front.Data.Model.MapUserAccountParticipant>
{
	public Guid MapUserAccountParticipantId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid? DataParticipantId { get; set; }
	public bool IsPic { get; set; }
	public long? ParticipantId { get; set; }
	public long? ParticipantMemberId { get; set; }
	public string ParticipantType { get; set; }
	public string StatusParticipant { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public Guid UserAccountId { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.MapUserAccountParticipant, MapUserAccountParticipantResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

