using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class BenefitPaymentRequest
{
	public string AddressLine { get; set; }
	public long? CoreParticipantId { get; set; }
	public long? CoreProductId { get; set; }
	public string District { get; set; }
	public DateTime? EffectiveWorkingDate { get; set; }
	public string Email { get; set; }
	public string EmployerName { get; set; }
	public DateTime? FormDate { get; set; }
	public string MobilePhone { get; set; }
	public string Municipal { get; set; }
	public string ActuarialParticipantTypeCode { get; set; }
	public string PensionBenefitTypeCode { get; set; }
	public string Name { get; set; }
	public ParticipantType ParticipantType { get; set; }
	public string PreviousRetirementType { get; set; }
	public string Province { get; set; }
	public DateTime? RetirementDecreeDate { get; set; }
	public string RetirementDecreeNumber { get; set; }
	public string Rt { get; set; }
	public string Rw { get; set; }
	public string Tin { get; set; }
	public DateTime? TransactionDate { get; set; }
	public string UrbanVillage { get; set; }
	public int? YearsOfService { get; set; }
	public string ZipCode { get; set; }

}

