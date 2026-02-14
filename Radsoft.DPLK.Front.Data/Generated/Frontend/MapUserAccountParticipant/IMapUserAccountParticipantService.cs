namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IMapUserAccountParticipantService
{
    Task<ObjectResponse<MapUserAccountParticipantResponse>> Get(Guid id);
    Task<ListResponse<MapUserAccountParticipantResponse>> List(ListRequest request);
    Task<StatusResponse> Add(MapUserAccountParticipantRequest request);
    Task<StatusResponse> Edit(Guid id, MapUserAccountParticipantRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

