namespace Radsoft.DPLK.Front.Core.Model;

public partial class ProductResponse: IMapResponse<ProductResponse, Radsoft.DPLK.Front.Data.Model.Product>
{
	public Guid Id { get; set; }
    public long CoreId { get; set; }
	public string Code { get; set; }
	public ProductContributionType ContributionType { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Name { get; set; }
	public ProductParticipantType ParticipantType { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.Product, ProductResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.ProductId))
            .ForMember(d => d.CoreId, opt => opt.MapFrom(s => s.CoreProductId))
            .ForMember(d => d.ContributionType, opt => opt.MapFrom(s => SetContributionType(s.ContributionType)))
            .ForMember(d => d.ParticipantType, opt => opt.MapFrom(s => SetProductParticipantType(s.ParticipantType)));
    }

    private ProductContributionType SetContributionType(string contributionType)
    {
        if (Enum.TryParse(contributionType, out ProductContributionType result))
            return result;
        return ProductContributionType.None;
    }

    private ProductParticipantType SetProductParticipantType(string participantType)
    {
        if (Enum.TryParse(participantType, out ProductParticipantType result))
            return result;
        return ProductParticipantType.None;
    }
}

