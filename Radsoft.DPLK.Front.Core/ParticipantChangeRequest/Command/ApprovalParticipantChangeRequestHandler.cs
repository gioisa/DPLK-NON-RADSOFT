using System.ComponentModel;
using System.Globalization;
using System.Text.Json;

namespace Radsoft.DPLK.Front.Core.Command;

internal class ApprovalParticipantChangeRequestHandler : IRequestHandler<ApprovalParticipantChangeRequestRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly ICompressHelper _CompressHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public ApprovalParticipantChangeRequestHandler(
        ILogger<ApprovalParticipantChangeRequestHandler> logger,
        IMapper mapper,
        IMediator mediator,
        ICompressHelper compressHelper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Mediator = mediator;
        _CompressHelper = compressHelper;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(ApprovalParticipantChangeRequestRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = await _Context.Entity<Data.Model.ParticipantChangeRequest>()
                .Where(a => a.ParticipantChangeRequestId == request.Id)
                .FirstOrDefaultAsync();

            if (data is null)
            {
                result.NotFound();
                return result;
            }

            data.NotesApproval = request.NotesApproval;
            data.Status = request.IsApprove ? StatusApproval.ActiveEdit.ToString() : StatusApproval.Rejected.ToString();
            data.UpdatedAt = DateTime.Now;
            data.UpdatedBy = request.UserAccountId.ToString();

            _Context.Update(data);

            if (data.ParticipantType == ParticipantType.Group.ToString())
            {
                var groupParticipantMember = await _Context.Entity<Data.Model.GroupParticipantMember>()
                    .Where(a => a.GroupParticipantMemberId == data.ParticipantId)
                    .FirstOrDefaultAsync();

                groupParticipantMember.Status = StatusApproval.Active.ToString();
                groupParticipantMember.UpdatedAt = DateTime.Now;
                groupParticipantMember.UpdatedBy = request.UserAccountId.ToString();

                _Context.Update(groupParticipantMember);
            }

            var commit = await _Context.Commit();
            if (!commit.Success)
            {
                _Logger.LogError(commit.ex, "Something went wrong while commit at Approval Participant Change Request");
                result.Error("Something went wrong while commit at Approval Participant Change Request", commit.Message);
                return result;
            }

            result.OK();

            if (!request.IsApprove)
                return result;

            if (data.ParticipantType == ParticipantType.Group.ToString())
            {
                var dataChangeJson = _CompressHelper.DecompressToString(data.DataChange);
                var dataChange = JsonSerializer.Deserialize<List<CompareDataWrapper>>(dataChangeJson);

                var groupParticipantMember = await _Context.Entity<Data.Model.GroupParticipantMember>()
                    .Include(a => a.GroupParticipantMemberRiskProfile)
                        .ThenInclude(a => a.GroupParticipantMemberRiskProfileAnswer)
                    .Where(a => a.GroupParticipantMemberId == data.ParticipantId)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                var groupParticipantMemberRiskProfile = groupParticipantMember.GroupParticipantMemberRiskProfile.FirstOrDefault();
                var groupParticipantMemberRiskProfileAnswers = groupParticipantMemberRiskProfile.GroupParticipantMemberRiskProfileAnswer.ToList();

                var dataInfo = dataChange.Where(a => a.Section == "Info").FirstOrDefault();
                if (dataInfo is not null)
                {
                    var columnAlias = new Dictionary<string, string>
                    {
                        ["GenderCode"] = "MvGender",
                        ["GradeCode"] = "MvGrade",
                        ["PositionCode"] = "MvPosition",
                        ["ProvinceCode"] = "MvProvince",
                        ["MunicipalCode"] = "MvMunicipal",
                        ["DistrictCode"] = "MvDistrict",
                        ["UrbanVillageCode"] = "MvUrbanVillage"
                    };

                    SetValue(groupParticipantMember, columnAlias, dataInfo.Items);
                }

                var editGroupParticipantMemberRequest = _Mapper.Map<EditGroupParticipantMemberRequest>(groupParticipantMember);
                editGroupParticipantMemberRequest.Id = data.ParticipantId;
                editGroupParticipantMemberRequest.UserAccountId = request.UserAccountId;
                editGroupParticipantMemberRequest.EffectiveWorkingDate = groupParticipantMember.EffectiveWorkingDate.ToDateTime(TimeOnly.MinValue);
                editGroupParticipantMemberRequest.Attachments = [];
                editGroupParticipantMemberRequest.AttachmentDeletedIds = [];

                var dataRiskProfile = dataChange.Where(a => a.Section == "RiskProfile").FirstOrDefault();
                if (dataRiskProfile is not null)
                {
                    SetValue(groupParticipantMemberRiskProfile, [], dataRiskProfile.Items);
                }

                editGroupParticipantMemberRequest.RiskProfile = new GroupParticipantMemberRiskProfileScoringRequest
                {
                    ProfileName = groupParticipantMemberRiskProfile.ProfileName,
                    TotalScore = groupParticipantMemberRiskProfile.TotalScore,
                    Date = groupParticipantMemberRiskProfile.Date.ToDateTime(TimeOnly.MinValue)
                };

                var dataRiskProfileAnswers = dataChange.Where(a => a.Section == "RiskProfileAnswer").ToList();
                if (dataRiskProfileAnswers is not null && dataRiskProfileAnswers.Count > 0)
                {
                    foreach (var item in dataRiskProfileAnswers)
                    {
                        var obj = groupParticipantMemberRiskProfileAnswers.Where(a => a.CoreRiskProfileQuestionId == int.Parse(item.Id)).FirstOrDefault();
                        SetValue(obj, [], item.Items);
                    }
                }

                editGroupParticipantMemberRequest.RiskProfile.Answers = [.. groupParticipantMemberRiskProfileAnswers.Select(a => new GroupParticipantMemberRiskProfileAnswerRequest
                {
                    CoreRiskProfileQuestionId = a.CoreRiskProfileQuestionId,
                    RiskProfileQuestionText = a.RiskProfileQuestionText,
                    CoreRiskProfileAnswerId = a.CoreRiskProfileAnswerId,
                    RiskProfileAnwserText = a.RiskProfileAnwserText,
                    Score = a.Score
                })];

                var dataFile = dataChange.Where(a => a.Section == "File").FirstOrDefault();
                if (dataFile is not null)
                {
                    #region Add
                    var addDataFiles = dataFile.Items.Where(a => a.Type == "Add").ToList();
                    foreach (var item in addDataFiles)
                    {
                        editGroupParticipantMemberRequest.Attachments.Add(new RepositoryRequest
                        {
                            Code = "0",
                            Modul = item.Field,
                            FileByte = JsonSerializer.Deserialize<FileByteModel>(item.AfterValue),
                            Description = "Update From Approval",
                            Replace = false
                        });
                    }
                    #endregion

                    #region delete
                    editGroupParticipantMemberRequest.AttachmentDeletedIds = [.. dataFile.Items.Where(a => a.Type == "Delete").Select(a => Guid.Parse(a.AfterValue))];
                    #endregion
                }

                result = await _Mediator.Send(editGroupParticipantMemberRequest);
            }
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Something went wrong at Approval Participant Change Request");
            result.Error("Something went wrong at Approval Participant Change Request", ex.Message);
        }
        return result;
    }

    private void SetValue(object obj, Dictionary<string, string> aliasFieldName, List<CompareData> data)
    {
        foreach (var item in data)
        {
            var fieldName = item.Field;
            if (aliasFieldName.TryGetValue(fieldName, out string _fieldName))
                fieldName = _fieldName;

            var info = obj.GetType().GetProperty(fieldName);

            if (item.Type.ToLower().Equals("datetime"))
            {
                string[] formats = ["yyyy-MM-dd HH.mm.ss", "yyyy-MM-dd HH:mm:ss"];
                var value = DateTime.ParseExact(item.AfterValue, formats, CultureInfo.InvariantCulture);

                info.SetValue(obj, value);
            }
            else
            {
                var _value = item.AfterValue;
                if (info.PropertyType.FullName.ToLower().Contains("dateonly"))
                    _value = _value[..10];

                var typeConverter = TypeDescriptor.GetConverter(info.PropertyType);
                var value = typeConverter.ConvertFromString(_value);

                info.SetValue(obj, value);
            }
        }
    }
}
