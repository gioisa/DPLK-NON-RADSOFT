namespace Radsoft.DPLK.Front.Core.Model;
public class PdpSettingDetailResponse : PdpSettingDetail, IMapResponse<PdpSettingDetailResponse, Data.Model.Pdpsetting>
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateOnly EffectiveDate { get; set; }
    public long OrganizationId { get; set; }
    public string OrganizationName { get; set; }
    public StatusApproval Status { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }

    //public PdpSettingDetail PdpSettingDetail { get; set; }

    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.Pdpsetting, PdpSettingDetailResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.CorePdpsettingId))
            .ForMember(d => d.OrganizationId, opt => opt.MapFrom(s => s.CoreOrganizationId))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)))
            .ForMember(d => d.EffectiveDate, opt => opt.MapFrom(s => s.EffectiveDate));
    }

    private StatusApproval SetStatus(string status)
    {
        if (Enum.TryParse(status, out StatusApproval value))
            return value;
        return StatusApproval.None;
    }
}
