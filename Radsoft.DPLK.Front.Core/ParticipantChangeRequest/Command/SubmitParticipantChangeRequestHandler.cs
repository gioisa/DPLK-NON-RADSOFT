using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class SubmitParticipantChangeRequestOuterRequest
{
    [Required]
    public long CoreParticipantId { get; set; }
    [Required]
    public string DataChange { get; set; }
    [Required]
    public Guid ParticipantId { get; set; }
    [Required]
    public ParticipantType ParticipantType { get; set; }
}

public class SubmitParticipantChangeRequestRequest : SubmitParticipantChangeRequestOuterRequest, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
}

#endregion

internal class SubmitParticipantChangeRequestHandler : IRequestHandler<SubmitParticipantChangeRequestRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IHttpRequestHelper _HttpRequestHelper;
    private readonly ICompressHelper _CompressHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;
    private readonly ApplicationConfig _ApplicationConfig;

    public SubmitParticipantChangeRequestHandler(
        ILogger<SubmitParticipantChangeRequestHandler> logger,
        IMapper mapper,
        IMediator mediator,
        IHttpRequestHelper httpRequestHelper,
        ICompressHelper compressHelper,
        IUnitOfWork<ApplicationDBContext> context,
        IOptions<ApplicationConfig> applicationConfigOptions
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Mediator = mediator;
        _HttpRequestHelper = httpRequestHelper;
        _CompressHelper = compressHelper;
        _Context = context;
        _ApplicationConfig = applicationConfigOptions.Value;
    }

    public async Task<StatusResponse> Handle(SubmitParticipantChangeRequestRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            byte[] dataChange = _CompressHelper.CompressString(request.DataChange);

            if (request.ParticipantType == ParticipantType.Individu)
            {
                var httpRequestResponse = _HttpRequestHelper.Response(
                    await _HttpRequestHelper.DoRequest<StatusResponse>(
                        httpMethod: HttpMethod.Post,
                        token: null,
                        url: $"{_ApplicationConfig.Integration.Core.ApiUrl}{_ApplicationConfig.Integration.Core.Endpoint.ParticipantChangeRequest}",
                        paramBody: new
                        {
                            ParticipantId = request.CoreParticipantId,
                            ParticipantType = request.ParticipantType,
                            DataChange = dataChange
                        },
                        additionalHeaders: new Dictionary<string, string>
                        {
                            [_ApplicationConfig.Integration.Core.ApiTokenKeyName] = _ApplicationConfig.Integration.Core.ApiTokenKeyValue
                        }
                    )
                );

                if (!httpRequestResponse.Succeeded && httpRequestResponse.Code == 500)
                    throw new Exception(httpRequestResponse.Message, new Exception(httpRequestResponse.Description));
                else if (!httpRequestResponse.Succeeded && httpRequestResponse.Code != 500)
                {
                    result.BadRequest(httpRequestResponse.GetErrorMessage());
                    return result;
                }

                var mapUserAccount = await _Context.Entity<Data.Model.MapUserAccountParticipant>()
                    .Where(a =>
                        a.ParticipantId == request.CoreParticipantId &&
                        a.DataParticipantId == request.ParticipantId &&
                        a.ParticipantType == request.ParticipantType.ToString()
                    )
                    .FirstOrDefaultAsync();

                mapUserAccount.StatusParticipant = StatusApproval.ProcessApprovalEdit.ToString();
                _Context.Update(mapUserAccount);
            }
            else if (request.ParticipantType == ParticipantType.Group)
            {
                var groupParticipantMember = await _Context.Entity<Data.Model.GroupParticipantMember>()
                    .Where(a => a.GroupParticipantMemberId == request.ParticipantId)
                    .FirstOrDefaultAsync();

                groupParticipantMember.Status = StatusApproval.ProcessApprovalEdit.ToString();

                _Context.Update(groupParticipantMember);
            }

            _Context.Add(new Data.Model.ParticipantChangeRequest
            {
                CreatedAt = DateTime.Now,
                CreatedBy = request.UserAccountId.ToString(),
                ParticipantType = request.ParticipantType.ToString(),
                ParticipantId = request.ParticipantId,
                CoreParticipantId = request.CoreParticipantId,
                DataChange = dataChange,
                Status = StatusApproval.ProcessApprovalEdit.ToString()
            });

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Error while commit at AddParticipantChangeRequestHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add ParticipantChangeRequest {request}", request);
            result.Error("Failed Add ParticipantChangeRequest", ex.Message);
        }
        return result;
    }
}

