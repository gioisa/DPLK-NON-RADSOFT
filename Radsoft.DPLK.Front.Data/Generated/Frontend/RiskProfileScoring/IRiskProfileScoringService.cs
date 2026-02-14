namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IRiskProfileScoringService
{
    Task<ObjectResponse<RiskProfileScoringResponse>> Get(long id);
    Task<ListResponse<RiskProfileScoringResponse>> List(ListRequest request);
    Task<StatusResponse> Add(RiskProfileScoringRequest request);
    Task<StatusResponse> Edit(long id, RiskProfileScoringRequest request);
    Task<StatusResponse> Delete (long id);
    
}

