namespace Radsoft.DPLK.Front.Core.Model;

public partial class PdpsettingDetailResponse : IMapResponse<PdpsettingDetailResponse, Radsoft.DPLK.Front.Data.Model.PdpsettingDetail>
{
	public Guid Id { get; set; }
	public long? CorePdpsettingDetailId { get; set; }
	public long? CorePdpsettingId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string FieldName { get; set; }
	public Guid PdpsettingId { get; set; }
	public string Type { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public string Value { get; set; }
	public string ValueType { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.PdpsettingDetail, PdpsettingDetailResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.PdpsettingDetailId));
    }
}

