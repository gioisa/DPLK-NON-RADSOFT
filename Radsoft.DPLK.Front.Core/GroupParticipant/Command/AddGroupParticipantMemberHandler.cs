using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddGroupParticipantMemberMapping : Profile
{
    public AddGroupParticipantMemberMapping()
    {
        CreateMap<AddGroupParticipantMemberRequest, GroupParticipantMemberRequest>().ReverseMap();
    }
}

#region Response
public class AddGroupParticipantMemberFromCoreResponse
{
    public string DocumentNo { get; set; }
    public long GroupParticipantMemberId { get; set; }
    public long GroupParticipantMemberRiskProfileId { get; set; }
    public List<AddGroupParticipantMemberRiskProfileAnswerFromCoreResponse> RiskProfileAnswers { get; set; } = [];
}

public class AddGroupParticipantMemberRiskProfileAnswerFromCoreResponse
{
    public long GroupParticipantMemberRiskProfileAnswerId { get; set; }
    public long RiskProfileQuestionId { get; set; }
    public long RiskProfileAnswerId { get; set; }
}
#endregion

public class AddGroupParticipantMemberRequest : GroupParticipantMemberRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.GroupParticipantMember, AddGroupParticipantMemberRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddGroupParticipantMemberRequest, Radsoft.DPLK.Front.Data.Model.GroupParticipantMember> map)
    {
        //use this for mapping
        map.ForMember(d => d.CreatedAt, opt => opt.MapFrom(s => DateTime.Now))
            .ForMember(d => d.CreatedBy, opt => opt.MapFrom(s => s.UserAccountId.ToString()))
            .ForMember(d => d.MvGender, opt => opt.MapFrom(s => s.GenderCode))
            .ForMember(d => d.MvGrade, opt => opt.MapFrom(s => s.GradeCode))
            .ForMember(d => d.MvPosition, opt => opt.MapFrom(s => s.PositionCode))
            .ForMember(d => d.MvProvince, opt => opt.MapFrom(s => s.ProvinceCode))
            .ForMember(d => d.MvMunicipal, opt => opt.MapFrom(s => s.MunicipalCode))
            .ForMember(d => d.MvDistrict, opt => opt.MapFrom(s => s.DistrictCode))
            .ForMember(d => d.MvUrbanVillage, opt => opt.MapFrom(s => s.UrbanVillageCode))
            .ForMember(d => d.EffectiveWorkingDate, opt => opt.MapFrom(s => s.EffectiveWorkingDate.ToDateOnly()));
    }
}
#endregion

internal class AddGroupParticipantMemberHandler : IRequestHandler<AddGroupParticipantMemberRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IHttpRequestHelper _HttpRequestHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;
    private readonly ApplicationConfig _ApplicationConfig;

    public AddGroupParticipantMemberHandler(
        ILogger<AddGroupParticipantMemberHandler> logger,
        IMapper mapper,
        IMediator mediator,
        IHttpRequestHelper httpRequestHelper,
        IUnitOfWork<ApplicationDBContext> context,
        IOptions<ApplicationConfig> applicationConfigOptions
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Mediator = mediator;
        _HttpRequestHelper = httpRequestHelper;
        _Context = context;
        _ApplicationConfig = applicationConfigOptions.Value;
    }

    public async Task<StatusResponse> Handle(AddGroupParticipantMemberRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            List<UploadRepositoryRequest> repositories = [];
            if (request.Attachments is not null && request.Attachments.Count > 0)
            {
                foreach (var attachment in request.Attachments)
                {
                    var obj = _Mapper.Map<UploadRepositoryRequest>(attachment);
                    obj.RepositoryId = Guid.NewGuid();
                    repositories.Add(obj);
                }
            }

            #region Send Data to Core
            var req = new
            {
                request.AddressLine1,
                request.BankAccountName,
                request.BankAccountNumber,
                BankId = request.CoreBankId,
                BankBranchId = request.CoreBankBranchId,
                request.DateOfBirth,
                request.EffectiveWorkingDate,
                request.Email,
                GroupParticipantId = request.CoreGroupParticipantId,
                request.IdCardNumber,
                request.MobilePhone,
                request.GenderCode,
                request.GradeCode,
                request.PositionCode,
                request.ProvinceCode,
                request.MunicipalCode,
                request.DistrictCode,
                request.UrbanVillageCode,
                request.Name,
                request.Nip,
                request.PensionAge,
                request.PlaceOfBirth,
                request.Rt,
                request.Rw,
                request.Tin,
                request.ZipCode,
                RiskProfile = new
                {
                    GroupParticipantMemberId = 0,
                    request.RiskProfile.Date,
                    request.RiskProfile.ProfileName,
                    request.RiskProfile.TotalScore,
                    Answers = request.RiskProfile.Answers.Select(a => new
                    {
                        GroupParticipantMemberRiskProfileId = 0,
                        RiskProfileQuestionId = a.CoreRiskProfileQuestionId,
                        a.RiskProfileQuestionText,
                        RiskProfileAnswerId = a.CoreRiskProfileAnswerId,
                        a.RiskProfileAnwserText,
                        a.Score
                    }).ToList()
                },
                Attachments = repositories.Select(a => new
                {
                    a.RepositoryId,
                    a.Modul,
                    a.FileByte,
                    a.Code,
                    a.Description,
                    a.Replace,
                    a.ModulId
                }).ToList()
            };

            var httpRequestResponse = _HttpRequestHelper.Response(
                await _HttpRequestHelper.DoRequest<ObjectResponse<AddGroupParticipantMemberFromCoreResponse>>(
                    httpMethod: HttpMethod.Post,
                    token: null,
                    url: $"{_ApplicationConfig.Integration.Core.ApiUrl}{_ApplicationConfig.Integration.Core.Endpoint.GroupParticipantMemberAdd}",
                    paramBody: req,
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
            #endregion

            #region Data
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.GroupParticipantMember>(request);

            data.Status = StatusApproval.Active.ToString();
            data.ParticipantStatus = ParticipantStatus.NonActive.ToString();
            data.IsRepresentative = false;
            data.IsTerminated = false;
            data.DocumentNo = httpRequestResponse.Data.DocumentNo;
            data.CoreGroupParticipantMemberId = httpRequestResponse.Data.GroupParticipantMemberId;
            data.GroupParticipantMemberRiskProfile = [];
            data.GroupParticipantMemberRiskProfile.Add(new Data.Model.GroupParticipantMemberRiskProfile
            {
                CreatedAt = DateTime.Now,
                CreatedBy = request.UserAccountId.ToString(),
                CoreGroupParticipantMemberRiskProfileId = httpRequestResponse.Data.GroupParticipantMemberRiskProfileId,
                CoreGroupParticipantMemberId = httpRequestResponse.Data.GroupParticipantMemberId,
                ProfileName = request.RiskProfile.ProfileName,
                Date = request.RiskProfile.Date.ToDateOnly(),
                TotalScore = request.RiskProfile.TotalScore,
                GroupParticipantMemberRiskProfileAnswer = [.. request.RiskProfile.Answers.Select(a => new Data.Model.GroupParticipantMemberRiskProfileAnswer
                {
                    CreatedAt = DateTime.Now,
                    CreatedBy = request.UserAccountId.ToString(),
                    CoreGroupParticipantMemberRiskProfileAnswerId = httpRequestResponse.Data.RiskProfileAnswers.Where(b => b.RiskProfileQuestionId == a.CoreRiskProfileQuestionId && b.RiskProfileAnswerId == a.CoreRiskProfileAnswerId).Select(b => b.GroupParticipantMemberRiskProfileAnswerId).FirstOrDefault(),
                    CoreGroupParticipantMemberRiskProfileId = httpRequestResponse.Data.GroupParticipantMemberRiskProfileId,
                    CoreRiskProfileQuestionId = a.CoreRiskProfileQuestionId,
                    RiskProfileQuestionText = a.RiskProfileQuestionText,
                    CoreRiskProfileAnswerId = a.CoreRiskProfileAnswerId,
                    RiskProfileAnwserText = a.RiskProfileAnwserText,
                    Score = a.Score
                })]
            });
            #endregion


            var commit = await _Context.AddSave(data);
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));

                foreach (var repository in repositories)
                {
                    repository.Code = data.GroupParticipantMemberId.ToString();
                    repository.UserAccountId = request.UserAccountId;
                    _Mediator.Enqueue($"Upload Repository for GroupParticipantMember '{data.Name}'", repository);
                }

                result.OK();
            }
            else
                result.Error("Error while commit at AddGroupParticipantMemberHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add GroupParticipantMember {request}", request);
            result.Error("Failed Add GroupParticipantMember", ex.Message);
        }
        return result;
    }
}

