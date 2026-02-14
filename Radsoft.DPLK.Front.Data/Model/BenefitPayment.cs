using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class BenefitPayment : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid BenefitPaymentId { get; set; }
    public string ParticipantType { get; set; }
    public long? CoreParticipantId { get; set; }
    public long? CoreProductId { get; set; }
    public DateOnly? TransactionDate { get; set; }
    public DateOnly? FormDate { get; set; }
    public string DocumentNo { get; set; }
    public string Name { get; set; }
    public string Tin { get; set; }
    public string MobilePhone { get; set; }
    public string Email { get; set; }
    public string MvPensionBenefitType { get; set; }
    public string MvActuarialParticipantType { get; set; }
    public string EmployerName { get; set; }
    public string AddressLine { get; set; }
    public string Rt { get; set; }
    public string Rw { get; set; }
    public string UrbanVillage { get; set; }
    public string District { get; set; }
    public string Municipal { get; set; }
    public string Province { get; set; }
    public string ZipCode { get; set; }
    public string RetirementDecreeNumber { get; set; }
    public DateOnly? RetirementDecreeDate { get; set; }
    public string PreviousRetirementType { get; set; }
    public DateOnly? EffectiveWorkingDate { get; set; }
    public int? YearsOfService { get; set; }
    public string Status { get; set; }
}
