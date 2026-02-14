using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.Command;

public class UploadGroupParticipantMemberFromCoreResponse
{
    public List<SyncGroupParticipantMemberModel> Members { get; set; }
    public List<string> ValidasiResults { get; set; }
}

internal class UploadGroupParticipantMemberHandler : IRequestHandler<UploadGroupParticipantMemberRequest, ObjectResponse<UploadGroupParticipantMemberResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IHttpRequestHelper _HttpRequestHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;
    private readonly ApplicationConfig _ApplicationConfig;

    public UploadGroupParticipantMemberHandler(
        ILogger<UploadGroupParticipantMemberHandler> logger,
        IMapper mapper,
        IHttpRequestHelper httpRequestHelper,
        IUnitOfWork<ApplicationDBContext> context,
        IOptions<ApplicationConfig> _ApplicationConfigOptions
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _HttpRequestHelper = httpRequestHelper;
        _Context = context;
        _ApplicationConfig = _ApplicationConfigOptions.Value;
    }

    public async Task<ObjectResponse<UploadGroupParticipantMemberResponse>> Handle(UploadGroupParticipantMemberRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<UploadGroupParticipantMemberResponse> result = new();
        try
        {
            result.Data = new UploadGroupParticipantMemberResponse
            {
                ValidasiResults = []
            };

            #region Send Data to Core
            var req = new
            {
                GroupParticipantId = request.CoreGroupParticipantId,
                request.File
            };

            var httpRequestResponse = _HttpRequestHelper.Response(
                await _HttpRequestHelper.DoRequest<ObjectResponse<UploadGroupParticipantMemberFromCoreResponse>>(
                    httpMethod: HttpMethod.Post,
                    token: null,
                    url: $"{_ApplicationConfig.Integration.Core.ApiUrl}{_ApplicationConfig.Integration.Core.Endpoint.GroupParticipantMemberUpload}",
                    paramBody: req,
                    additionalHeaders: new Dictionary<string, string>
                    {
                        [_ApplicationConfig.Integration.Core.ApiTokenKeyName] = _ApplicationConfig.Integration.Core.ApiTokenKeyValue
                    }
                )
            );

            if (!httpRequestResponse.Succeeded && httpRequestResponse.Code == 500)
                throw new Exception(httpRequestResponse.Message, new Exception(httpRequestResponse.Description));
            else if (!httpRequestResponse.Succeeded && httpRequestResponse.Code == 406)
            {
                result.Data.ValidasiResults = httpRequestResponse.Data.ValidasiResults;
                result.NotAcceptable();
                return result;
            }
            else if (!httpRequestResponse.Succeeded && httpRequestResponse.Code != 500)
            {
                result.BadRequest(httpRequestResponse.GetErrorMessage());
                return result;
            }
            #endregion

            var members = _Mapper.Map<List<Data.Model.GroupParticipantMember>>(httpRequestResponse.Data.Members);
            members.ForEach(a =>
            {
                a.GroupParticipantId = request.GroupParticipantId;
                a.CreatedAt = DateTime.Now;
                a.CreatedBy = request.UserAccountId.ToString();
            });

            _Context.Add(members);

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                result.OK();
            }
            else
            {
                _Logger.LogError(commit.ex, "Something went wrong while commit at Upload Group Participant Member");
                result.Error("Something went wrong while commit at Upload Group Participant Member", commit.Message);
            }
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Something went wrong at Upload Group Participant Member");
            result.Error("Something went wrong at Upload Group Participant Member", ex.Message);
        }
        return result;
    }
}
