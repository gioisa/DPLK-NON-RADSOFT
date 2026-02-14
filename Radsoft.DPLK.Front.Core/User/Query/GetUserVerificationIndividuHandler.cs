using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.User.Query;

internal class GetUserVerificationIndividuHandler : IRequestHandler<GetUserVerificationIndividuRequest, ObjectResponse<GetUserVerificationIndividuResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IHttpRequestHelper _HttpRequestHelper;
    private readonly ApplicationConfig _ApplicationConfig;

    public GetUserVerificationIndividuHandler(
        ILogger<GetUserVerificationIndividuHandler> logger,
        IMediator mediator,
        IHttpRequestHelper httpRequestHelper,
        IOptions<ApplicationConfig> applicationConfigOptions
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _HttpRequestHelper = httpRequestHelper;
        _ApplicationConfig = applicationConfigOptions.Value;
    }

    public async Task<ObjectResponse<GetUserVerificationIndividuResponse>> Handle(GetUserVerificationIndividuRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GetUserVerificationIndividuResponse> result = new();
        try
        {
            var httpRequestResponse = _HttpRequestHelper.Response(
                await _HttpRequestHelper.DoRequest<ObjectResponse<GetUserVerificationIndividuResponse>>(
                    httpMethod: HttpMethod.Post,
                    token: null,
                    url: $"{_ApplicationConfig.Integration.Core.ApiUrl}{_ApplicationConfig.Integration.Core.Endpoint.VerificationIndividu}",
                    paramBody: request,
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
            _Logger.LogError(ex, "Failed Get User Verification Individu :: {request}", request);
            result.Error("Failed Get User Verification Individu", ex.Message);
        }
        return result;
    }
}
