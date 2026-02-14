namespace Radsoft.DPLK.Front.Core.Command;

internal class UpdateGroupParticipantMemberFromCoreHandler : IRequestHandler<UpdateGroupParticipantMemberFromCoreRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UpdateGroupParticipantMemberFromCoreHandler(
        ILogger<UpdateGroupParticipantMemberFromCoreHandler> logger,
        IMediator mediator,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Mediator = mediator;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(UpdateGroupParticipantMemberFromCoreRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var sync = await _Mediator.Send(new GetSyncParticipantGroupMemberRequest
            {
                GroupParticipantMemberId = request.CoreGroupParticipantMemberId
            });

            if (!sync.Succeeded)
            {
                result.BadRequest(sync.GetErrorMessage());
                return result;
            }

            int dataAddOrChangeCount = 0;

            #region Member
            var member = await _Context.Entity<Data.Model.GroupParticipantMember>()
                .Where(a => a.CoreGroupParticipantMemberId == request.CoreGroupParticipantMemberId)
                .FirstOrDefaultAsync();

            if (sync.Data.Member is not null)
            {
                dataAddOrChangeCount++;

                var data = _Mapper.Map(sync.Data.Member, member);
                data.UpdatedAt = DateTime.Now;
                data.UpdatedBy = request.UserAccountId.ToString();

                _Context.Update(data);
            }
            #endregion

            #region Risk Profile
            if (sync.Data.RiskProfile is not null)
            {
                dataAddOrChangeCount++;

                var riskProfile = await _Context.Entity<Data.Model.GroupParticipantMemberRiskProfile>()
                    .Where(a => a.GroupParticipantMemberId == member.GroupParticipantMemberId && a.CoreGroupParticipantMemberRiskProfileId == sync.Data.RiskProfile.GroupParticipantMemberRiskProfileId)
                    .Include(a => a.GroupParticipantMemberRiskProfileAnswer)
                    .FirstOrDefaultAsync();

                if (riskProfile is not null)
                {
                    var data = _Mapper.Map(sync.Data.RiskProfile, riskProfile);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    if (sync.Data.RiskProfileAnswers is not null && sync.Data.RiskProfileAnswers.Any(a => a.GroupParticipantMemberRiskProfileId == data.CoreGroupParticipantMemberRiskProfileId))
                    {
                        var riskProfileAnswer = sync.Data.RiskProfileAnswers
                            .Where(a => a.GroupParticipantMemberRiskProfileId == data.CoreGroupParticipantMemberRiskProfileId)
                            .ToList();

                        var edit = data.GroupParticipantMemberRiskProfileAnswer
                            .Where(a => riskProfileAnswer.Any(b => b.GroupParticipantMemberRiskProfileAnswerId == a.CoreGroupParticipantMemberRiskProfileAnswerId))
                            .ToList();

                        foreach (var e in edit)
                        {
                            var obj = riskProfileAnswer
                                .Where(a => a.GroupParticipantMemberRiskProfileAnswerId == e.CoreGroupParticipantMemberRiskProfileAnswerId)
                                .FirstOrDefault();

                            e.CoreRiskProfileQuestionId = obj.RiskProfileQuestionId;
                            e.RiskProfileQuestionText = obj.RiskProfileQuestionText;
                            e.CoreRiskProfileAnswerId = obj.RiskProfileAnswerId;
                            e.RiskProfileAnwserText = obj.RiskProfileAnwserText;
                            e.Score = obj.Score;

                            sync.Data.RiskProfileAnswers.Remove(obj);
                        }

                        var add = sync.Data.RiskProfileAnswers
                            .Where(a => !data.GroupParticipantMemberRiskProfileAnswer.Any(b => b.CoreGroupParticipantMemberRiskProfileAnswerId == a.GroupParticipantMemberRiskProfileAnswerId))
                            .ToList();

                        foreach (var a in add)
                        {
                            var obj = _Mapper.Map<Data.Model.GroupParticipantMemberRiskProfileAnswer>(a);
                            obj.CreatedAt = DateTime.Now;
                            obj.CreatedBy = request.UserAccountId.ToString();

                            data.GroupParticipantMemberRiskProfileAnswer.Add(obj);
                            sync.Data.RiskProfileAnswers.Remove(a);
                        }
                    }
                    
                    _Context.Update(data);
                }
                else
                {
                    var data = _Mapper.Map<Data.Model.GroupParticipantMemberRiskProfile>(sync.Data.RiskProfile);
                    data.GroupParticipantMemberId = member.GroupParticipantMemberId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    if (sync.Data.RiskProfileAnswers is not null && sync.Data.RiskProfileAnswers.Any(a => a.GroupParticipantMemberRiskProfileId == data.CoreGroupParticipantMemberRiskProfileId))
                    {
                        foreach (var item in sync.Data.RiskProfileAnswers.Where(a => a.GroupParticipantMemberRiskProfileId == data.CoreGroupParticipantMemberRiskProfileId).ToList())
                        {
                            var obj = _Mapper.Map<Data.Model.GroupParticipantMemberRiskProfileAnswer>(item);
                            obj.CreatedAt = DateTime.Now;
                            obj.CreatedBy = request.UserAccountId.ToString();

                            data.GroupParticipantMemberRiskProfileAnswer.Add(obj);
                            sync.Data.RiskProfileAnswers.Remove(item);
                        }
                    }

                    _Context.Add(data);
                }
            }
            #endregion

            #region Risk Profile Answers
            if (sync.Data.RiskProfileAnswers is not null && sync.Data.RiskProfileAnswers.Count > 0)
            {
                var riskProfile = await _Context.Entity<Data.Model.GroupParticipantMemberRiskProfile>()
                    .Where(a => a.GroupParticipantMemberId == member.GroupParticipantMemberId)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                var riskProfileAnswerId = sync.Data.RiskProfileAnswers.Select(a => a.GroupParticipantMemberRiskProfileAnswerId).Distinct().ToList();
                var riskProfileAnswers = await _Context.Entity<Data.Model.GroupParticipantMemberRiskProfileAnswer>()
                    .Where(a => a.GroupParticipantMemberRiskProfile.GroupParticipantMemberId == member.GroupParticipantMemberId && riskProfileAnswerId.Contains(a.CoreGroupParticipantMemberRiskProfileAnswerId.Value))
                    .ToListAsync();

                dataAddOrChangeCount++;

                var edit = riskProfileAnswers
                    .Where(a => sync.Data.RiskProfileAnswers.Any(b => b.GroupParticipantMemberRiskProfileAnswerId == a.CoreGroupParticipantMemberRiskProfileAnswerId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.Data.RiskProfileAnswers.Where(a => a.GroupParticipantMemberRiskProfileAnswerId == e.CoreGroupParticipantMemberRiskProfileAnswerId).FirstOrDefault();
                    var data = _Mapper.Map(obj, e);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    _Context.Update(data);
                }

                var add = sync.Data.RiskProfileAnswers
                    .Where(a => !riskProfileAnswers.Any(b => b.CoreGroupParticipantMemberRiskProfileAnswerId == a.GroupParticipantMemberRiskProfileAnswerId))
                    .ToList();

                foreach (var a in add)
                {
                    var data = _Mapper.Map<Data.Model.GroupParticipantMemberRiskProfileAnswer>(a);
                    data.GroupParticipantMemberRiskProfileId = riskProfile.GroupParticipantMemberRiskProfileId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    _Context.Add(data);
                }
            }
            #endregion

            if (dataAddOrChangeCount > 0)
            {
                var commit = await _Context.Commit();
                if (!commit.Success)
                {
                    _Logger.LogError(commit.ex, "Something went wrong while commit");
                    result.Error("Something went wrong while commit", commit.Message);
                    return result;
                }
            }

            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Update Group Participant Member");
            result.Error("Failed Update Group Participant Member", ex.Message);
        }
        return result;
    }
}
