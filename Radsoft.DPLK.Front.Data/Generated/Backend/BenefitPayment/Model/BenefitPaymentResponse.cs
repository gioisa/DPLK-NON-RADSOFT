using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class BenefitPaymentResponse : IMapResponse<BenefitPaymentResponse, Radsoft.DPLK.Front.Data.Model.BenefitPayment>
{
	public Guid BenefitPaymentId { get; set; }
	public string AddressLine { get; set; }
	public long? CoreParticipantId { get; set; }
	public long? CoreProductId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string District { get; set; }
	public string DocumentNo { get; set; }
	public DateOnly? EffectiveWorkingDate { get; set; }
	public string Email { get; set; }
	public string EmployerName { get; set; }
	public DateOnly? FormDate { get; set; }
	public string MobilePhone { get; set; }
	public string Municipal { get; set; }
	public string MvActuarialParticipantType { get; set; }
	public string MvPensionBenefitType { get; set; }
	public string Name { get; set; }
	public string ParticipantType { get; set; }
	public string PreviousRetirementType { get; set; }
	public string Province { get; set; }
	public DateOnly? RetirementDecreeDate { get; set; }
	public string RetirementDecreeNumber { get; set; }
	public string Rt { get; set; }
	public string Rw { get; set; }
	public string Status { get; set; }
	public string Tin { get; set; }
	public DateOnly? TransactionDate { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public string UrbanVillage { get; set; }
	public int? YearsOfService { get; set; }
	public string ZipCode { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.BenefitPayment, BenefitPaymentResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

