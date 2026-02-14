using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.Query;

internal class GetSyncParticipantIndividuHandler : IRequestHandler<GetSyncParticipantIndividuRequest, ObjectResponse<GetSyncParticipantIndividuResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IHttpRequestHelper _HttpRequestHelper;
    private readonly ApplicationConfig _ApplicationConfig;

    public GetSyncParticipantIndividuHandler(
        ILogger<GetSyncParticipantIndividuHandler> logger,
        IMediator mediator,
        IHttpRequestHelper httpRequestHelper,
        IOptions<ApplicationConfig> applicationConfigOptions)
    {
        _Logger = logger;
        _Mediator = mediator;
        _HttpRequestHelper = httpRequestHelper;
        _ApplicationConfig = applicationConfigOptions.Value;
    }

    public async Task<ObjectResponse<GetSyncParticipantIndividuResponse>> Handle(GetSyncParticipantIndividuRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GetSyncParticipantIndividuResponse> result = new();
        try
        {
            var apiPath = _ApplicationConfig.Integration.Core.Endpoint.SyncParticipantIndividu.Replace("{participantId}", request.ParticipantId.ToString());
            var httpRequestResponse = _HttpRequestHelper.Response(
                await _HttpRequestHelper.DoRequest<ObjectResponse<GetSyncParticipantIndividuResponse>>(
                    httpMethod: HttpMethod.Get,
                    token: null,
                    url: $"{_ApplicationConfig.Integration.Core.ApiUrl}{apiPath}",
                    paramBody: null,
                    additionalHeaders: new Dictionary<string, string>
                    {
                        [_ApplicationConfig.Integration.Core.ApiTokenKeyName] = _ApplicationConfig.Integration.Core.ApiTokenKeyValue
                    }
                )
            );

            if (!httpRequestResponse.Succeeded && httpRequestResponse.Code == 500)
                throw new Exception(httpRequestResponse.Message, new Exception(httpRequestResponse.Description));

            result = httpRequestResponse;
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Sync Get Participant Individu");
            result.Error("Failed Sync Get Participant Individu", ex.Message);
        }
        return result;
    }
}
