namespace Radsoft.DPLK.Front.App.Client.Services;

#region Response
public class RiskProfileQuestionResponse
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public int? Ordinal { get; set; }
    public string Question { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public List<RiskProfileAnswerResponse> Answers { get; set; } = [];
}

public class RiskProfileAnswerResponse
{
    public long Id { get; set; }
    public string Answer { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string Description { get; set; }
    public int? Ordinal { get; set; }
    public long RiskProfileQuestionId { get; set; }
    public int Score { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class RiskProfileScoringResponse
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
}
#endregion

public interface IRiskProfileService
{
    Task<ListResponse<RiskProfileQuestionResponse>> ListQuestion(ListRequest request);
    Task<ListResponse<RiskProfileScoringResponse>> ListScoring(ListRequest request);
}

public class RiskProfileService : IRiskProfileService
{
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public RiskProfileService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }

    public async Task<ListResponse<RiskProfileQuestionResponse>> ListQuestion(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<RiskProfileQuestionResponse>>(HttpMethod.Post, $"/v1/RiskProfile/list_question", request));
    }

    public async Task<ListResponse<RiskProfileScoringResponse>> ListScoring(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<RiskProfileScoringResponse>>(HttpMethod.Post, $"/v1/RiskProfile/list_scoring", request));
    }
}
