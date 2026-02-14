using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.User.Query;

internal class GetUserRegistrationCheckGroupHandler : IRequestHandler<GetUserRegistrationCheckGroupRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IHttpRequestHelper _HttpRequestHelper;
    private readonly ApplicationConfig _ApplicationConfig;

    public GetUserRegistrationCheckGroupHandler(
        ILogger<GetUserRegistrationCheckGroupHandler> logger,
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

    public async Task<StatusResponse> Handle(GetUserRegistrationCheckGroupRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var httpRequestResponse = _HttpRequestHelper.Response(
                await _HttpRequestHelper.DoRequest<StatusResponse>(
                    httpMethod: HttpMethod.Get,
                    token: null,
                    url: $"{_ApplicationConfig.Integration.Core.ApiUrl}{_ApplicationConfig.Integration.Core.Endpoint.CheckGroup}?email={request.Email}",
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
            _Logger.LogError(ex, "Failed Get User Registration Check Group :: {request}", request);
            result.Error("Failed Get User Registration Check Group", ex.Message);
        }
        return result;
    }
}
