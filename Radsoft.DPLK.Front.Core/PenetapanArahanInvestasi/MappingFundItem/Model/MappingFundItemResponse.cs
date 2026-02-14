namespace Radsoft.DPLK.Front.Core.Model;

public partial class MappingFundItemResponse : IMapResponse<MappingFundItemResponse, Radsoft.DPLK.Front.Data.Model.MappingFundItem>
{
	public Guid Id { get; set; }
	public long? CoreFundId { get; set; }
    public string FundName { get; set; }
    public string FundDescription { get; set; }
    public MasterValueReferenceModel FundType { get; set; }
    public MasterValueReferenceModel FundCurrency { get; set; }
    public MasterValueReferenceModel FundRisk { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid MappingFundId { get; set; }
	public int? Persentase { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.MappingFundItem, MappingFundItemResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.MappingFundItemId));
    }
}

