using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditGroupParticipantMemberMapping : Profile
{
    public EditGroupParticipantMemberMapping()
    {
        CreateMap<EditGroupParticipantMemberRequest, GroupParticipantMemberRequest>().ReverseMap();
        CreateMap<Data.Model.GroupParticipantMember, EditGroupParticipantMemberRequest>()
            .ForMember(d => d.RiskProfile, opt => opt.Ignore())
            .ForMember(d => d.Attachments, opt => opt.Ignore())
            .ForMember(d => d.AttachmentDeletedIds, opt => opt.Ignore())
            .ForMember(d => d.GenderCode, opt => opt.MapFrom(s => s.MvGender))
            .ForMember(d => d.GradeCode, opt => opt.MapFrom(s => s.MvGrade))
            .ForMember(d => d.PositionCode, opt => opt.MapFrom(s => s.MvPosition))
            .ForMember(d => d.ProvinceCode, opt => opt.MapFrom(s => s.MvProvince))
            .ForMember(d => d.MunicipalCode, opt => opt.MapFrom(s => s.MvMunicipal))
            .ForMember(d => d.DistrictCode, opt => opt.MapFrom(s => s.MvDistrict))
            .ForMember(d => d.UrbanVillageCode, opt => opt.MapFrom(s => s.MvUrbanVillage))
            .ForMember(d => d.EffectiveWorkingDate, opt => opt.MapFrom(s => s.EffectiveWorkingDate.ToDateTime(TimeOnly.MinValue)))
            .ReverseMap()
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

public class EditGroupParticipantMemberRequest : GroupParticipantMemberRequest, IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
}
#endregion

internal class EditGroupParticipantMemberHandler : IRequestHandler<EditGroupParticipantMemberRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IHttpRequestHelper _HttpRequestHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;
    private readonly ApplicationConfig _ApplicationConfig;

    public EditGroupParticipantMemberHandler(
        ILogger<EditGroupParticipantMemberHandler> logger,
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

    public async Task<StatusResponse> Handle(EditGroupParticipantMemberRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Data.Model.GroupParticipantMember>()
                .Include(a => a.GroupParticipantMemberRiskProfile)
                    .ThenInclude(a => a.GroupParticipantMemberRiskProfileAnswer)
                .Where(d => d.GroupParticipantMemberId == request.Id)
                .FirstOrDefaultAsync();

            if (existingItems is null)
            {
                result.NotFound($"Id GroupParticipantMember {request.Id} Tidak Ditemukan");
                return result;
            }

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
                GroupParticipantMemberId = existingItems.CoreGroupParticipantMemberId,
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
                }).ToList(),
                request.AttachmentDeletedIds
            };

            var httpRequestResponse = _HttpRequestHelper.Response(
                await _HttpRequestHelper.DoRequest<ObjectResponse<AddGroupParticipantMemberFromCoreResponse>>(
                    httpMethod: HttpMethod.Post,
                    token: null,
                    url: $"{_ApplicationConfig.Integration.Core.ApiUrl}{_ApplicationConfig.Integration.Core.Endpoint.GroupParticipantMemberEdit}",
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

            var item = _Mapper.Map(request, existingItems);
            item.UpdatedBy = request.UserAccountId.ToString();
            item.UpdatedAt = DateTime.Now;

            var riskProfile = item.GroupParticipantMemberRiskProfile.FirstOrDefault();
            riskProfile.UpdatedAt = DateTime.Now;
            riskProfile.UpdatedBy = "DPLK Front System";
            riskProfile.ProfileName = request.RiskProfile.ProfileName;
            riskProfile.Date = request.RiskProfile.Date.ToDateOnly();
            riskProfile.TotalScore = request.RiskProfile.TotalScore;

            foreach (var answer in riskProfile.GroupParticipantMemberRiskProfileAnswer)
            {
                var obj = request.RiskProfile.Answers.Where(d => d.CoreRiskProfileQuestionId == answer.CoreRiskProfileQuestionId).FirstOrDefault();
                answer.UpdatedAt = DateTime.Now;
                answer.UpdatedBy = "DPLK Front System";
                answer.RiskProfileQuestionText = obj.RiskProfileQuestionText;
                answer.CoreRiskProfileAnswerId = obj.CoreRiskProfileAnswerId;
                answer.RiskProfileAnwserText = obj.RiskProfileAnwserText;
                answer.Score = obj.Score;
            }

            var commit = await _Context.UpdateSave(item);
            if (commit.Success)
            {
                if (request.AttachmentDeletedIds.Count > 0)
                {
                    await _Context.Entity<Data.Model.Repository>()
                        .Where(a => request.AttachmentDeletedIds.Contains(a.RepositoryId))
                        .ExecuteDeleteAsync();
                }

                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));

                foreach (var repository in repositories)
                {
                    repository.Code = item.GroupParticipantMemberId.ToString();
                    repository.UserAccountId = request.UserAccountId;
                    _Mediator.Enqueue($"Upload Repository for GroupParticipantMember '{item.Name}'", repository);
                }

                result.OK();
            }
            else
                result.Error("Error while commit at EditGroupParticipantMemberHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");

        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit GroupParticipantMember {request}", request);
            result.Error("Failed Edit GroupParticipantMember", ex.Message);
        }
        return result;
    }
}

