namespace Radsoft.DPLK.Front.Core.Model;

public partial class RiskProfileScoringResponse: IMapResponse<RiskProfileScoringResponse, Radsoft.DPLK.Front.Data.Model.RiskProfileScoring>
{
	public long Id { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Description { get; set; }
	public string ProfileName { get; set; }
	public int ScoreFrom { get; set; }
	public int ScoreTo { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.RiskProfileScoring, RiskProfileScoringResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.RiskProfileScoringId));
    }
}

