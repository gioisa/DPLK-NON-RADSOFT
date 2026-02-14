using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ParticipantBeneficiaryResponse
{
	public Guid ParticipantBeneficiaryId { get; set; }
	public long? CoreParticipantBeneficiaryId { get; set; }
	public long? CoreParticipantId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateTime? DateOfBirth { get; set; }
	public string IdNumber { get; set; }
	public bool? IsDeleted { get; set; }
	public string MvBeneficiaryRelation { get; set; }
	public string Name { get; set; }
	public Guid ParticipantId { get; set; }
	public string PlaceOfBirth { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

