using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

internal class UpdateParticipantHandler : IRequestHandler<UpdateParticipantRequest, ObjectResponse<Guid>>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UpdateParticipantHandler(
        ILogger<UpdateParticipantHandler> logger,
        IMediator mediator,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Mediator = mediator;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<Guid>> Handle(UpdateParticipantRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<Guid> result = new();
        try
        {
            var sync = await _Mediator.Send(new GetSyncParticipantIndividuRequest
            {
                ParticipantId = request.CoreParticipantId
            });

            if (!sync.Succeeded)
            {
                result.BadRequest(sync.GetErrorMessage());
                return result;
            }

            Guid participantId = Guid.Empty;
            int dataAddOrChangeCount = 0;

            #region Participant
            var participant = await _Context.Entity<Data.Model.Participant>()
                .Where(a => a.CoreParticipantId == request.CoreParticipantId)
                .FirstOrDefaultAsync();

            participantId = participant?.ParticipantId ?? Guid.NewGuid();

            if (sync.Data.Participant is not null)
            {
                dataAddOrChangeCount++;

                if (participant is not null)
                {
                    var data = _Mapper.Map(sync.Data.Participant, participant);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    _Context.Update(data);
                }
                else
                {
                    var data = _Mapper.Map<Data.Model.Participant>(sync.Data.Participant);
                    data.ParticipantId = participantId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    _Context.Add(data);
                }
            }
            #endregion

            #region Addresses
            if (sync.Data.Addresses is not null && sync.Data.Addresses.Count > 0)
            {
                dataAddOrChangeCount++;

                var addressIds = sync.Data.Addresses.Select(a => a.ParticipantAddressId).Distinct().ToList();
                var addresses = await _Context.Entity<Data.Model.ParticipantAddress>()
                    .Where(a => a.ParticipantId == participantId && addressIds.Contains(a.CoreParticipantAddressId.Value))
                    .ToListAsync();

                var edit = addresses
                    .Where(a => sync.Data.Addresses.Any(b => b.ParticipantAddressId == a.CoreParticipantAddressId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.Data.Addresses.Where(a => a.ParticipantAddressId == e.CoreParticipantAddressId)
                        .FirstOrDefault();
                    var data = _Mapper.Map(obj, e);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    _Context.Update(data);
                }

                var add = sync.Data.Addresses
                    .Where(a => !addresses.Any(b => b.CoreParticipantAddressId == a.ParticipantAddressId))
                    .ToList();

                foreach (var a in add)
                {
                    var data = _Mapper.Map<Data.Model.ParticipantAddress>(a);
                    data.ParticipantId = participantId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    _Context.Add(data);
                }
            }
            #endregion

            #region Bank Accounts
            if (sync.Data.BankAccounts is not null && sync.Data.BankAccounts.Count > 0)
            {
                dataAddOrChangeCount++;

                var bankAccountIds = sync.Data.BankAccounts
                    .Select(a => a.ParticipantBankAccountId)
                    .Distinct()
                    .ToList();
                var bankAccounts = await _Context.Entity<Data.Model.ParticipantBankAccount>()
                    .Where(a => a.ParticipantId == participantId && bankAccountIds.Contains(a.CoreParticipantBankAccountId.Value))
                    .ToListAsync();

                var edit = bankAccounts
                    .Where(a => sync.Data.BankAccounts.Any(b => b.ParticipantBankAccountId == a.CoreParticipantBankAccountId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.Data.BankAccounts
                        .Where(a => a.ParticipantBankAccountId == e.CoreParticipantBankAccountId)
                        .FirstOrDefault();
                    var data = _Mapper.Map(obj, e);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    _Context.Update(data);
                }

                var add = sync.Data.BankAccounts
                    .Where(a => !bankAccounts.Any(b => b.CoreParticipantBankAccountId == a.ParticipantBankAccountId))
                    .ToList();

                foreach (var a in add)
                {
                    var data = _Mapper.Map<Data.Model.ParticipantBankAccount>(a);
                    data.ParticipantId = participantId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    _Context.Add(data);
                }
            }
            #endregion

            #region Beneficiaries
            if (sync.Data.Beneficiaries is not null && sync.Data.Beneficiaries.Count > 0)
            {
                dataAddOrChangeCount++;

                var beneficiaryIds = sync.Data.Beneficiaries
                    .Select(a => a.ParticipantBeneficiaryId)
                    .Distinct()
                    .ToList();
                var beneficiaries = await _Context.Entity<Data.Model.ParticipantBeneficiary>()
                    .Where(a => a.ParticipantId == participantId && beneficiaryIds.Contains(a.CoreParticipantBeneficiaryId.Value))
                    .ToListAsync();
                var edit = beneficiaries
                    .Where(a => sync.Data.Beneficiaries.Any(b => b.ParticipantBeneficiaryId == a.CoreParticipantBeneficiaryId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.Data.Beneficiaries
                        .Where(a => a.ParticipantBeneficiaryId == e.CoreParticipantBeneficiaryId)
                        .FirstOrDefault();
                    var data = _Mapper.Map(obj, e);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    _Context.Update(data);
                }

                var add = sync.Data.Beneficiaries
                    .Where(a => !beneficiaries.Any(b => b.CoreParticipantBeneficiaryId == a.ParticipantBeneficiaryId))
                    .ToList();

                foreach (var a in add)
                {
                    var data = _Mapper.Map<Data.Model.ParticipantBeneficiary>(a);
                    data.ParticipantId = participantId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    _Context.Add(data);
                }
            }
            #endregion

            #region Investment
            if (sync.Data.Investment is not null)
            {
                dataAddOrChangeCount++;

                var investment = await _Context.Entity<Data.Model.ParticipantInvestment>()
                    .Where(a => a.ParticipantId == participantId && a.CoreParticipantInvestmentId == sync.Data.Investment.ParticipantInvestmentId)
                    .FirstOrDefaultAsync();

                if (investment is not null)
                {
                    var data = _Mapper.Map(sync.Data.Investment, investment);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    _Context.Update(data);
                }
                else
                {
                    var data = _Mapper.Map<Data.Model.ParticipantInvestment>(sync.Data.Investment);
                    data.ParticipantId = participantId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    _Context.Add(data);
                }
            }
            #endregion

            #region Risk Profile
            if (sync.Data.RiskProfile is not null)
            {
                dataAddOrChangeCount++;

                var riskProfile = await _Context.Entity<Data.Model.ParticipantRiskProfile>()
                    .Where(a => a.ParticipantId == participantId && a.CoreParticipantRiskProfileId == sync.Data.RiskProfile.ParticipantRiskProfileId)
                    .Include(a => a.ParticipantRiskProfileAnswer)
                    .FirstOrDefaultAsync();

                if (riskProfile is not null)
                {
                    var data = _Mapper.Map(sync.Data.RiskProfile, riskProfile);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    if (sync.Data.RiskProfileAnswers is not null && sync.Data.RiskProfileAnswers.Any(a => a.ParticipantRiskProfileId == data.CoreParticipantRiskProfileId))
                    {
                        var riskProfileAnswer = sync.Data.RiskProfileAnswers
                            .Where(a => a.ParticipantRiskProfileId == data.CoreParticipantRiskProfileId)
                            .ToList();

                        var edit = data.ParticipantRiskProfileAnswer
                            .Where(a => riskProfileAnswer.Any(b => b.ParticipantRiskProfileAnswerId == a.CoreParticipantRiskProfileAnswerId))
                            .ToList();

                        foreach (var e in edit)
                        {
                            var obj = riskProfileAnswer
                                .Where(a => a.ParticipantRiskProfileAnswerId == e.CoreParticipantRiskProfileAnswerId)
                                .FirstOrDefault();

                            e.CoreRiskProfileQuestionId = obj.RiskProfileQuestionId;
                            e.RiskProfileQuestionText = obj.RiskProfileQuestionText;
                            e.CoreRiskProfileAnswerId = obj.RiskProfileAnswerId;
                            e.RiskProfileAnwserText = obj.RiskProfileAnwserText;
                            e.Score = obj.Score;

                            sync.Data.RiskProfileAnswers.Remove(obj);
                        }

                        var add = riskProfileAnswer
                            .Where(a => !data.ParticipantRiskProfileAnswer.Any(b => b.CoreParticipantRiskProfileAnswerId == a.ParticipantRiskProfileAnswerId))
                            .ToList();

                        foreach (var a in add)
                        {
                            var obj = _Mapper.Map<Data.Model.ParticipantRiskProfileAnswer>(a);
                            obj.CreatedAt = DateTime.Now;
                            obj.CreatedBy = request.UserAccountId.ToString();

                            data.ParticipantRiskProfileAnswer.Add(obj);
                            sync.Data.RiskProfileAnswers.Remove(a);
                        }
                    }

                    _Context.Update(data);
                }
                else
                {
                    var data = _Mapper.Map<Data.Model.ParticipantRiskProfile>(sync.Data.RiskProfile);
                    data.ParticipantId = participantId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    if (sync.Data.RiskProfileAnswers is not null && sync.Data.RiskProfileAnswers.Any(a => a.ParticipantRiskProfileId == data.CoreParticipantRiskProfileId))
                    {
                        foreach (var item in sync.Data.RiskProfileAnswers.Where(a => a.ParticipantRiskProfileId == data.CoreParticipantRiskProfileId).ToList())
                        {
                            var obj = _Mapper.Map<Data.Model.ParticipantRiskProfileAnswer>(item);
                            obj.CreatedAt = DateTime.Now;
                            obj.CreatedBy = request.UserAccountId.ToString();

                            data.ParticipantRiskProfileAnswer.Add(obj);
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
                var riskProfile = await _Context.Entity<Data.Model.ParticipantRiskProfile>()
                    .Where(a => a.ParticipantId == participantId)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                var riskProfileAnswerId = sync.Data.RiskProfileAnswers.Select(a => a.ParticipantRiskProfileAnswerId).Distinct().ToList();
                var riskProfileAnswers = await _Context.Entity<Data.Model.ParticipantRiskProfileAnswer>()
                    .Where(a => a.ParticipantRiskProfile.ParticipantId == participantId && riskProfileAnswerId.Contains(a.CoreParticipantRiskProfileAnswerId.Value))
                    .ToListAsync();

                dataAddOrChangeCount++;

                var edit = riskProfileAnswers
                    .Where(a => sync.Data.RiskProfileAnswers.Any(b => b.ParticipantRiskProfileAnswerId == a.CoreParticipantRiskProfileAnswerId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.Data.RiskProfileAnswers.Where(a => a.ParticipantRiskProfileAnswerId == e.CoreParticipantRiskProfileAnswerId).FirstOrDefault();
                    var data = _Mapper.Map(obj, e);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    _Context.Update(data);
                }

                var add = sync.Data.RiskProfileAnswers
                    .Where(a => !riskProfileAnswers.Any(b => b.CoreParticipantRiskProfileAnswerId == a.ParticipantRiskProfileAnswerId))
                    .ToList();

                foreach (var a in add)
                {
                    var data = _Mapper.Map<Data.Model.ParticipantRiskProfileAnswer>(a);
                    data.ParticipantRiskProfileId = riskProfile.ParticipantRiskProfileId;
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

            result.Data = participantId;
            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Update Participant");
            result.Error("Failed Update Participant", ex.Message);
        }
        return result;
    }
}
