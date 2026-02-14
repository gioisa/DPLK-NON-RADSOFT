namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IRiskProfileQuestionService
{
    Task<ObjectResponse<RiskProfileQuestionResponse>> Get(long id);
    Task<ListResponse<RiskProfileQuestionResponse>> List(ListRequest request);
    Task<StatusResponse> Add(RiskProfileQuestionRequest request);
    Task<StatusResponse> Edit(long id, RiskProfileQuestionRequest request);
    Task<StatusResponse> Delete (long id);
    
}

