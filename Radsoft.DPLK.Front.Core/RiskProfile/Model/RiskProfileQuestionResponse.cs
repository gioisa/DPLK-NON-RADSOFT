namespace Radsoft.DPLK.Front.Core.Model;

public partial class RiskProfileQuestionResponse: IMapResponse<RiskProfileQuestionResponse, Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion>
{
	public long Id { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public int? Ordinal { get; set; }
	public string Question { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
    public List<RiskProfileAnswerResponse> Answers { get; set; }

    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion, RiskProfileQuestionResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.RiskProfileQuestionId))
            .ForMember(d => d.Answers, opt => opt.MapFrom(s => s.RiskProfileAnswer));
    }
}

