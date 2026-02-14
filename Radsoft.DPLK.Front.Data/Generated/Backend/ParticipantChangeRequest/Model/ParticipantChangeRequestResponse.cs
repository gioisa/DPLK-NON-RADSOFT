using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantChangeRequestResponse : IMapResponse<ParticipantChangeRequestResponse, Radsoft.DPLK.Front.Data.Model.ParticipantChangeRequest>
{
	public Guid ParticipantChangeRequestId { get; set; }
	public long CoreParticipantId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public byte[] DataChange { get; set; }
	public string NotesApproval { get; set; }
	public Guid ParticipantId { get; set; }
	public string ParticipantType { get; set; }
	public string Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.ParticipantChangeRequest, ParticipantChangeRequestResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

