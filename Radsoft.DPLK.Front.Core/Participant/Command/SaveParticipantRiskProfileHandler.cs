namespace Radsoft.DPLK.Front.Core.Command;

internal class SaveParticipantRiskProfileHandler : IRequestHandler<SaveParticipantRiskProfileRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public SaveParticipantRiskProfileHandler(
        ILogger<SaveParticipantRiskProfileHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(SaveParticipantRiskProfileRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = await _Context.Entity<Data.Model.ParticipantRiskProfile>()
                .Include(a => a.ParticipantRiskProfileAnswer)
                .Where(a => a.ParticipantId == request.ParticipantId)
                .FirstOrDefaultAsync();

            #region Add
            if (data is null)
            {
                _Context.Add(new Data.Model.ParticipantRiskProfile
                {
                    CreatedAt = DateTime.Now,
                    CreatedBy = request.UserAccountId.ToString(),
                    ParticipantId = request.ParticipantId,
                    Date = DateTime.Now.ToDateOnly(),
                    TotalScore = request.TotalScore,
                    ProfileName = request.ProfileName,
                    ParticipantRiskProfileAnswer = [..request.Answer.Select(a => new Data.Model.ParticipantRiskProfileAnswer
                    {
                        CreatedAt = DateTime.Now,
                        CreatedBy = request.UserAccountId.ToString(),
                        CoreRiskProfileQuestionId = a.CoreRiskProfileQuestionId,
                        RiskProfileQuestionText = a.RiskProfileQuestionText,
                        CoreRiskProfileAnswerId = a.CoreRiskProfileAnswerId,
                        RiskProfileAnwserText = a.RiskProfileAnwserText,
                        Score = a.Score
                    })]
                });
            }
            #endregion

            #region Edit
            else
            {
                data.UpdatedAt = DateTime.Now;
                data.UpdatedBy = request.UserAccountId.ToString();
                data.Date = DateTime.Now.ToDateOnly();
                data.TotalScore = request.TotalScore;
                data.ProfileName = request.ProfileName;

                #region Edit
                var edit = data.ParticipantRiskProfileAnswer
                    .Where(a => request.Answer.Any(b => b.CoreRiskProfileQuestionId == a.CoreRiskProfileQuestionId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = request.Answer
                        .Where(a => a.CoreRiskProfileQuestionId == e.CoreRiskProfileQuestionId)
                        .FirstOrDefault();

                    e.UpdatedAt = DateTime.Now;
                    e.UpdatedBy = request.UserAccountId.ToString();
                    e.RiskProfileQuestionText = obj.RiskProfileQuestionText;
                    e.CoreRiskProfileAnswerId = obj.CoreRiskProfileAnswerId;
                    e.RiskProfileAnwserText = obj.RiskProfileAnwserText;
                    e.Score = obj.Score;
                }
                #endregion

                #region Add
                var add = request.Answer
                    .Where(a => !data.ParticipantRiskProfileAnswer.Any(b => b.CoreRiskProfileQuestionId == a.CoreRiskProfileQuestionId))
                    .ToList();

                if (add.Count > 0)
                {
                    data.ParticipantRiskProfileAnswer = [..request.Answer.Select(a => new Data.Model.ParticipantRiskProfileAnswer
                    {
                        CreatedAt = DateTime.Now,
                        CreatedBy = request.UserAccountId.ToString(),
                        CoreRiskProfileQuestionId = a.CoreRiskProfileQuestionId,
                        RiskProfileQuestionText = a.RiskProfileQuestionText,
                        CoreRiskProfileAnswerId = a.CoreRiskProfileAnswerId,
                        RiskProfileAnwserText = a.RiskProfileAnwserText,
                        Score = a.Score
                    })];
                }
                #endregion

                _Context.Update(data);
            }
            #endregion

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _Mediator.Enqueue($"Save Participant Risk Profile :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Something went wrong while commit at Save Participant Risk Profile", commit.Message);
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Save Participant Risk Profile");
            result.Error("Failed Save Participant Risk Profile", ex.Message);
        }
        return result;
    }
}
