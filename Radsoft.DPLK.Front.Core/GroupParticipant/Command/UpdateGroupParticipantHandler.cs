namespace Radsoft.DPLK.Front.Core.Command;

internal class UpdateGroupParticipantHandler : IRequestHandler<UpdateGroupParticipantRequest, ObjectResponse<Guid>>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UpdateGroupParticipantHandler(
        ILogger<UpdateGroupParticipantHandler> logger,
        IMediator mediator,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Mediator = mediator;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<Guid>> Handle(UpdateGroupParticipantRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<Guid> result = new();
        try
        {
            var sync = await _Mediator.Send(new GetSyncParticipantGroupRequest
            {
                GroupParticipantId = request.CoreGroupParticipantId
            });

            if (!sync.Succeeded)
            {
                result.BadRequest(sync.GetErrorMessage());
                return result;
            }

            Guid groupParticipantId = Guid.Empty;
            int dataAddOrChangeCount = 0;

            #region Group Participant
            var groupParticipant = await _Context.Entity<Data.Model.GroupParticipant>()
                .Where(a => a.CoreGroupParticipantId == request.CoreGroupParticipantId)
                .FirstOrDefaultAsync();

            groupParticipantId = groupParticipant?.GroupParticipantId ?? Guid.NewGuid();

            if (sync.Data.GroupParticipant is not null)
            {
                dataAddOrChangeCount++;

                if (groupParticipant is not null)
                {
                    var data = _Mapper.Map(sync.Data.GroupParticipant, groupParticipant);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    _Context.Update(data);
                }
                else
                {
                    var data = _Mapper.Map<Data.Model.GroupParticipant>(sync.Data.GroupParticipant);
                    data.GroupParticipantId = groupParticipantId;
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

                var addressId = sync.Data.Addresses.Select(a => a.GroupParticipantAddressId).Distinct().ToList();
                var addresses = await _Context.Entity<Data.Model.GroupParticipantAddress>()
                    .Where(a => a.GroupParticipantId == groupParticipantId && addressId.Contains(a.CoreGroupParticipantAddressId.Value))
                    .ToListAsync();

                var edit = addresses
                    .Where(a => sync.Data.Addresses.Any(b => b.GroupParticipantAddressId == a.CoreGroupParticipantAddressId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.Data.Addresses.Where(a => a.GroupParticipantAddressId == e.CoreGroupParticipantAddressId)
                        .FirstOrDefault();
                    var data = _Mapper.Map(obj, e);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    _Context.Update(data);
                }

                var add = sync.Data.Addresses
                    .Where(a => !addresses.Any(b => b.CoreGroupParticipantAddressId == a.GroupParticipantAddressId))
                    .ToList();

                foreach (var a in add)
                {
                    var data = _Mapper.Map<Data.Model.GroupParticipantAddress>(a);
                    data.GroupParticipantId = groupParticipantId;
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

                var beneficiaryIds = sync.Data.Beneficiaries.Select(a => a.GroupParticipantBeneficiaryId).Distinct().ToList();
                var beneficiaries = await _Context.Entity<Data.Model.GroupParticipantBeneficiary>()
                    .Where(a => a.GroupParticipantId == groupParticipantId && beneficiaryIds.Contains(a.CoreGroupParticipantBeneficiaryId.Value))
                    .ToListAsync();

                var edit = beneficiaries
                    .Where(a => sync.Data.Beneficiaries.Any(b => b.GroupParticipantBeneficiaryId == a.CoreGroupParticipantBeneficiaryId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.Data.Beneficiaries.Where(a => a.GroupParticipantBeneficiaryId == e.CoreGroupParticipantBeneficiaryId)
                        .FirstOrDefault();
                    var data = _Mapper.Map(obj, e);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    _Context.Update(data);
                }

                var add = sync.Data.Beneficiaries
                    .Where(a => !beneficiaries.Any(b => b.CoreGroupParticipantBeneficiaryId == a.GroupParticipantBeneficiaryId))
                    .ToList();

                foreach (var a in add)
                {
                    var data = _Mapper.Map<Data.Model.GroupParticipantBeneficiary>(a);
                    data.GroupParticipantId = groupParticipantId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    _Context.Add(data);
                }
            }
            #endregion

            #region Bods
            if (sync.Data.Bods is not null && sync.Data.Bods.Count > 0)
            {
                dataAddOrChangeCount++;

                var bodIds = sync.Data.Bods.Select(a => a.GroupParticipantBodId).Distinct().ToList();
                var bods = await _Context.Entity<Data.Model.GroupParticipantBod>()
                    .Where(a => a.GroupParticipantId == groupParticipantId && bodIds.Contains(a.CoreGroupParticipantBodId.Value))
                    .ToListAsync();

                var edit = bods
                    .Where(a => sync.Data.Bods.Any(b => b.GroupParticipantBodId == a.CoreGroupParticipantBodId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.Data.Bods.Where(a => a.GroupParticipantBodId == e.CoreGroupParticipantBodId)
                        .FirstOrDefault();
                    var data = _Mapper.Map(obj, e);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    _Context.Update(data);
                }

                var add = sync.Data.Bods
                    .Where(a => !bods.Any(b => b.CoreGroupParticipantBodId == a.GroupParticipantBodId))
                    .ToList();

                foreach (var a in add)
                {
                    var data = _Mapper.Map<Data.Model.GroupParticipantBod>(a);
                    data.GroupParticipantId = groupParticipantId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    _Context.Add(data);
                }
            }
            #endregion

            #region Investment
            if (sync.Data.Investment is not null)
            {
                var investment = await _Context.Entity<Data.Model.GroupParticipantInvestment>()
                    .Where(a => a.GroupParticipantId == groupParticipantId && a.CoreGroupParticipantInvestmentId == sync.Data.Investment.GroupParticipantInvestmentId)
                    .FirstOrDefaultAsync();

                dataAddOrChangeCount++;

                if (investment is not null)
                {
                    var data = _Mapper.Map(sync.Data.Investment, investment);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    _Context.Update(data);
                }
                else
                {
                    var data = _Mapper.Map<Data.Model.GroupParticipantInvestment>(sync.Data.Investment);
                    data.GroupParticipantId = groupParticipantId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    _Context.Add(data);
                }
            }
            #endregion

            #region Members
            if (sync.Data.Members is not null && sync.Data.Members.Count > 0)
            {
                dataAddOrChangeCount++;

                var memberids = sync.Data.Members.Select(a => a.GroupParticipantMemberId).Distinct().ToList();
                var Members = await _Context.Entity<Data.Model.GroupParticipantMember>()
                    .Where(a => a.GroupParticipantId == groupParticipantId && memberids.Contains(a.CoreGroupParticipantMemberId.Value))
                    .Include(a => a.GroupParticipantMemberRiskProfile)
                        .ThenInclude(a => a.GroupParticipantMemberRiskProfileAnswer)
                    .Include(a => a.GroupParticipantMemberBeneficiary)
                    .ToListAsync();

                var edit = Members
                    .Where(a => sync.Data.Members.Any(b => b.GroupParticipantMemberId == a.CoreGroupParticipantMemberId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.Data.Members
                        .Where(a => a.GroupParticipantMemberId == e.CoreGroupParticipantMemberId)
                        .FirstOrDefault();
                    var data = _Mapper.Map(obj, e);
                    data.Status = StatusApproval.Active.ToString();
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    if (sync.Data.MemberRiskProfiles is not null && sync.Data.MemberRiskProfiles.Any(x => x.GroupParticipantMemberId == e.CoreGroupParticipantMemberId))
                    {
                        var memberRiskProfiles = sync.Data.MemberRiskProfiles
                            .Where(x => x.GroupParticipantMemberId == e.CoreGroupParticipantMemberId)
                            .ToList();

                        var edit1 = data.GroupParticipantMemberRiskProfile
                            .Where(a => memberRiskProfiles.Any(b => b.GroupParticipantMemberRiskProfileId == a.CoreGroupParticipantMemberRiskProfileId))
                            .ToList();

                        foreach (var e1 in edit1)
                        {
                            var obj1 = memberRiskProfiles
                                .Where(a => a.GroupParticipantMemberRiskProfileId == e1.CoreGroupParticipantMemberRiskProfileId)
                                .FirstOrDefault();

                            e1.UpdatedAt = DateTime.Now;
                            e1.UpdatedBy = request.UserAccountId.ToString();
                            e1.Date = obj1.Date;
                            e1.TotalScore = obj1.TotalScore;
                            e1.ProfileName = obj1.ProfileName;

                            if (sync.Data.MemberRiskProfileAnswers is not null && sync.Data.MemberRiskProfileAnswers.Any(x => x.GroupParticipantMemberRiskProfileId == e1.CoreGroupParticipantMemberRiskProfileId))
                            {
                                var memberRiskProfileAnswers = sync.Data.MemberRiskProfileAnswers
                                    .Where(x => x.GroupParticipantMemberRiskProfileId == e1.CoreGroupParticipantMemberRiskProfileId)
                                    .ToList();

                                var edit2 = e1.GroupParticipantMemberRiskProfileAnswer
                                    .Where(a => memberRiskProfileAnswers.Any(b => b.GroupParticipantMemberRiskProfileAnswerId == a.CoreGroupParticipantMemberRiskProfileAnswerId))
                                    .ToList();

                                foreach (var e2 in edit2)
                                {
                                    var obj2 = memberRiskProfileAnswers
                                        .Where(a => a.GroupParticipantMemberRiskProfileAnswerId == e2.CoreGroupParticipantMemberRiskProfileAnswerId)
                                        .FirstOrDefault();

                                    e2.UpdatedAt = DateTime.Now;
                                    e2.UpdatedBy = request.UserAccountId.ToString();
                                    e2.CoreRiskProfileQuestionId = obj2.RiskProfileQuestionId;
                                    e2.RiskProfileQuestionText = obj2.RiskProfileQuestionText;
                                    e2.CoreRiskProfileAnswerId = obj2.RiskProfileAnswerId;
                                    e2.RiskProfileAnwserText = obj2.RiskProfileAnwserText;
                                    e2.Score = obj2.Score;

                                    sync.Data.MemberRiskProfileAnswers.Remove(obj2);
                                }

                                var add2 = memberRiskProfileAnswers
                                    .Where(a => !e1.GroupParticipantMemberRiskProfileAnswer.Any(b => b.CoreGroupParticipantMemberRiskProfileAnswerId == a.GroupParticipantMemberRiskProfileAnswerId))
                                    .ToList();
                                foreach (var a2 in add2)
                                {
                                    var obj2 = _Mapper.Map<Data.Model.GroupParticipantMemberRiskProfileAnswer>(a2);
                                    obj2.CreatedAt = DateTime.Now;
                                    obj2.CreatedBy = request.UserAccountId.ToString();

                                    e1.GroupParticipantMemberRiskProfileAnswer.Add(obj2);
                                    sync.Data.MemberRiskProfileAnswers.Remove(a2);
                                }
                            }

                            sync.Data.MemberRiskProfiles.Remove(obj1);
                        }

                        var add1 = memberRiskProfiles
                            .Where(a => !e.GroupParticipantMemberRiskProfile.Any(b => b.CoreGroupParticipantMemberRiskProfileId == a.GroupParticipantMemberRiskProfileId))
                            .ToList();

                        foreach (var a1 in add1)
                        {
                            var obj1 = _Mapper.Map<Data.Model.GroupParticipantMemberRiskProfile>(a1);
                            obj1.CreatedAt = DateTime.Now;
                            obj1.CreatedBy = request.UserAccountId.ToString();

                            if (sync.Data.MemberRiskProfileAnswers is not null && sync.Data.MemberRiskProfileAnswers.Any(x => x.GroupParticipantMemberRiskProfileId == a1.GroupParticipantMemberRiskProfileId))
                            {
                                foreach (var a2 in sync.Data.MemberRiskProfileAnswers.Where(x => x.GroupParticipantMemberRiskProfileId == a1.GroupParticipantMemberRiskProfileId).ToList())
                                {
                                    var obj2 = _Mapper.Map<Data.Model.GroupParticipantMemberRiskProfileAnswer>(a2);
                                    obj2.CreatedAt = DateTime.Now;
                                    obj2.CreatedBy = request.UserAccountId.ToString();

                                    obj1.GroupParticipantMemberRiskProfileAnswer.Add(obj2);
                                    sync.Data.MemberRiskProfileAnswers.Remove(a2);
                                }
                            }

                            data.GroupParticipantMemberRiskProfile.Add(obj1);
                            sync.Data.MemberRiskProfiles.Remove(a1);
                        }
                    }

                    if (sync.Data.MemberBeneficiaries is not null && sync.Data.MemberBeneficiaries.Any(x => x.GroupParticipantMemberId == e.CoreGroupParticipantMemberId))
                    {
                        var memberBeneficiaries = sync.Data.MemberBeneficiaries
                            .Where(a => a.GroupParticipantMemberId == e.CoreGroupParticipantMemberId)
                            .ToList();

                        var edit1 = data.GroupParticipantMemberBeneficiary
                            .Where(a => memberBeneficiaries.Any(b => b.GroupParticipantMemberBeneficiaryId == a.CoreGroupParticipantMemberBeneficiaryId))
                            .ToList();

                        foreach (var e1 in edit1)
                        {
                            var obj1 = memberBeneficiaries
                                .Where(a => a.GroupParticipantMemberBeneficiaryId == e1.CoreGroupParticipantMemberBeneficiaryId)
                                .FirstOrDefault();

                            e1.UpdatedAt = DateTime.Now;
                            e1.UpdatedBy = request.UserAccountId.ToString();
                            e1.Name = obj1.Name;
                            e1.DateOfBirth = obj1.DateOfBirth;
                            e1.PlaceOfBirth = obj1.PlaceOfBirth;
                            e1.IdNumber = obj1.IdNumber;
                            e1.MvBeneficiaryRelation = obj1.MvBeneficiaryRelation;
                            e1.IsDeleted = obj1.IsDeleted;

                            sync.Data.MemberBeneficiaries.Remove(obj1);
                        }

                        var add1 = memberBeneficiaries
                            .Where(a => !e.GroupParticipantMemberBeneficiary.Any(b => b.CoreGroupParticipantMemberBeneficiaryId == a.GroupParticipantMemberBeneficiaryId))
                            .ToList();

                        foreach (var a1 in add1)
                        {
                            var obj1 = _Mapper.Map<Data.Model.GroupParticipantMemberBeneficiary>(a1);
                            obj1.CreatedAt = DateTime.Now;
                            obj1.CreatedBy = request.UserAccountId.ToString();

                            data.GroupParticipantMemberBeneficiary.Add(obj1);
                            sync.Data.MemberBeneficiaries.Remove(a1);
                        }
                    }

                    _Context.Update(data);
                }

                var add = sync.Data.Members
                    .Where(a => !Members.Any(b => b.CoreGroupParticipantMemberId == a.GroupParticipantMemberId))
                    .ToList();

                foreach (var a in add)
                {
                    var data = _Mapper.Map<Data.Model.GroupParticipantMember>(a);
                    data.GroupParticipantId = groupParticipantId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    if (sync.Data.MemberRiskProfiles is not null && sync.Data.MemberRiskProfiles.Any(x => x.GroupParticipantMemberId == a.GroupParticipantMemberId))
                    {
                        foreach (var a1 in sync.Data.MemberRiskProfiles.Where(x => x.GroupParticipantMemberId == a.GroupParticipantMemberId).ToList())
                        {
                            var obj = _Mapper.Map<Data.Model.GroupParticipantMemberRiskProfile>(a1);
                            obj.CreatedAt = DateTime.Now;
                            obj.CreatedBy = request.UserAccountId.ToString();

                            if (sync.Data.MemberRiskProfileAnswers is not null && sync.Data.MemberRiskProfileAnswers.Any(x => x.GroupParticipantMemberRiskProfileId == a1.GroupParticipantMemberRiskProfileId))
                            {
                                foreach (var a2 in sync.Data.MemberRiskProfileAnswers.Where(x => x.GroupParticipantMemberRiskProfileId == a1.GroupParticipantMemberRiskProfileId).ToList())
                                {
                                    var obj2 = _Mapper.Map<Data.Model.GroupParticipantMemberRiskProfileAnswer>(a2);
                                    obj2.CreatedAt = DateTime.Now;
                                    obj2.CreatedBy = request.UserAccountId.ToString();

                                    obj.GroupParticipantMemberRiskProfileAnswer.Add(obj2);
                                    sync.Data.MemberRiskProfileAnswers.Remove(a2);
                                }
                            }

                            data.GroupParticipantMemberRiskProfile.Add(obj);
                            sync.Data.MemberRiskProfiles.Remove(a1);
                        }
                    }

                    if (sync.Data.MemberBeneficiaries is not null && sync.Data.MemberBeneficiaries.Any(x => x.GroupParticipantMemberId == a.GroupParticipantMemberId))
                    {
                        foreach (var a1 in sync.Data.MemberBeneficiaries.Where(x => x.GroupParticipantMemberId == a.GroupParticipantMemberId).ToList())
                        {
                            var obj = _Mapper.Map<Data.Model.GroupParticipantMemberBeneficiary>(a1);
                            obj.CreatedAt = DateTime.Now;
                            obj.CreatedBy = request.UserAccountId.ToString();
                            data.GroupParticipantMemberBeneficiary.Add(obj);
                            sync.Data.MemberBeneficiaries.Remove(a1);
                        }
                    }

                    _Context.Add(data);
                }
            }
            #endregion

            #region Member Risk Profiles
            if (sync.Data.MemberRiskProfiles is not null && sync.Data.MemberRiskProfiles.Count > 0)
            {
                dataAddOrChangeCount++;

                var memberIds = sync.Data.MemberRiskProfiles.Select(a => a.GroupParticipantMemberId).Distinct().ToList();
                var members = await _Context.Entity<Data.Model.GroupParticipantMember>()
                    .Where(a => a.GroupParticipantId == groupParticipantId && memberIds.Contains(a.CoreGroupParticipantMemberId.Value))
                    .AsNoTracking()
                    .ToListAsync();

                var memberRiskProfileIds = sync.Data.MemberRiskProfiles.Select(a => a.GroupParticipantMemberRiskProfileId).Distinct().ToList();
                var memberRiskProfiles = await _Context.Entity<Data.Model.GroupParticipantMemberRiskProfile>()
                    .Where(a => a.GroupParticipantMember.GroupParticipantId == groupParticipantId && memberRiskProfileIds.Contains(a.CoreGroupParticipantMemberRiskProfileId.Value))
                    .ToListAsync();

                var edit = memberRiskProfiles
                    .Where(a => sync.Data.MemberRiskProfiles.Any(b => b.GroupParticipantMemberRiskProfileId == a.CoreGroupParticipantMemberRiskProfileId))
                    .ToList();
                
                foreach (var e in edit)
                {
                    var obj = sync.Data.MemberRiskProfiles
                        .Where(a => a.GroupParticipantMemberRiskProfileId == e.CoreGroupParticipantMemberRiskProfileId)
                        .FirstOrDefault();

                    e.UpdatedAt = DateTime.Now;
                    e.UpdatedBy = request.UserAccountId.ToString();
                    e.Date = obj.Date;
                    e.TotalScore = obj.TotalScore;
                    e.ProfileName = obj.ProfileName;

                    if (sync.Data.MemberRiskProfileAnswers is not null && sync.Data.MemberRiskProfileAnswers.Any(x => x.GroupParticipantMemberRiskProfileId == e.CoreGroupParticipantMemberRiskProfileId))
                    {
                        var memberRiskProfileAnswers = sync.Data.MemberRiskProfileAnswers
                            .Where(x => x.GroupParticipantMemberRiskProfileId == e.CoreGroupParticipantMemberRiskProfileId)
                            .ToList();

                        var edit1 = e.GroupParticipantMemberRiskProfileAnswer
                            .Where(a => memberRiskProfileAnswers.Any(b => b.GroupParticipantMemberRiskProfileAnswerId == a.CoreGroupParticipantMemberRiskProfileAnswerId))
                            .ToList();

                        foreach (var e1 in edit1)
                        {
                            var obj1 = memberRiskProfileAnswers
                                .Where(a => a.GroupParticipantMemberRiskProfileAnswerId == e1.CoreGroupParticipantMemberRiskProfileAnswerId)
                                .FirstOrDefault();

                            e1.UpdatedAt = DateTime.Now;
                            e1.UpdatedBy = request.UserAccountId.ToString();
                            e1.CoreRiskProfileQuestionId = obj1.RiskProfileQuestionId;
                            e1.RiskProfileQuestionText = obj1.RiskProfileQuestionText;
                            e1.CoreRiskProfileAnswerId = obj1.RiskProfileAnswerId;
                            e1.RiskProfileAnwserText = obj1.RiskProfileAnwserText;
                            e1.Score = obj1.Score;

                            sync.Data.MemberRiskProfileAnswers.Remove(obj1);
                        }

                        var add1 = memberRiskProfileAnswers
                            .Where(a => !e.GroupParticipantMemberRiskProfileAnswer.Any(b => b.CoreGroupParticipantMemberRiskProfileAnswerId == a.GroupParticipantMemberRiskProfileAnswerId))
                            .ToList();

                        foreach (var a1 in add1)
                        {
                            var obj1 = _Mapper.Map<Data.Model.GroupParticipantMemberRiskProfileAnswer>(a1);
                            obj1.CreatedAt = DateTime.Now;
                            obj1.CreatedBy = request.UserAccountId.ToString();

                            e.GroupParticipantMemberRiskProfileAnswer.Add(obj1);
                            sync.Data.MemberRiskProfileAnswers.Remove(a1);
                        }
                    }
                }

                var add = sync.Data.MemberRiskProfiles
                    .Where(a => !memberRiskProfiles.Any(b => b.CoreGroupParticipantMemberRiskProfileId == a.GroupParticipantMemberRiskProfileId))
                    .ToList();

                foreach (var a in add)
                {
                    var memberObj = members.Where(x => x.CoreGroupParticipantMemberId == a.GroupParticipantMemberId).FirstOrDefault();

                    var data = _Mapper.Map<Data.Model.GroupParticipantMemberRiskProfile>(a);
                    data.GroupParticipantMemberId = memberObj.GroupParticipantMemberId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    if (sync.Data.MemberRiskProfileAnswers is not null && sync.Data.MemberRiskProfileAnswers.Any(x => x.GroupParticipantMemberRiskProfileId == a.GroupParticipantMemberRiskProfileId))
                    {
                        foreach (var a1 in sync.Data.MemberRiskProfileAnswers.Where(x => x.GroupParticipantMemberRiskProfileId == a.GroupParticipantMemberRiskProfileId).ToList())
                        {
                            var obj = _Mapper.Map<Data.Model.GroupParticipantMemberRiskProfileAnswer>(a);
                            obj.CreatedAt = DateTime.Now;
                            obj.CreatedBy = request.UserAccountId.ToString();

                            data.GroupParticipantMemberRiskProfileAnswer.Add(obj);
                            sync.Data.MemberRiskProfileAnswers.Remove(a1);
                        }
                    }

                    _Context.Add(data);
                }

            }
            #endregion

            #region Member Risk Profile Answers
            if (sync.Data.MemberRiskProfileAnswers is not null && sync.Data.MemberRiskProfileAnswers.Count > 0)
            {
                dataAddOrChangeCount++;

                var memberRiskProfileIds = sync.Data.MemberRiskProfileAnswers.Select(a => a.GroupParticipantMemberRiskProfileId).Distinct().ToList();
                var memberRiskProfiles = await _Context.Entity<Data.Model.GroupParticipantMemberRiskProfile>()
                    .Where(a => a.GroupParticipantMember.GroupParticipantId == groupParticipantId && memberRiskProfileIds.Contains(a.CoreGroupParticipantMemberRiskProfileId.Value))
                    .AsNoTracking()
                    .ToListAsync();

                var memberRiskProfileAnswerIds = sync.Data.MemberRiskProfileAnswers.Select(a => a.GroupParticipantMemberRiskProfileAnswerId).Distinct().ToList();
                var memberRiskProfileAnswers = await _Context.Entity<Data.Model.GroupParticipantMemberRiskProfileAnswer>()
                    .Where(a => a.GroupParticipantMemberRiskProfile.GroupParticipantMember.GroupParticipantId == groupParticipantId && memberRiskProfileAnswerIds.Contains(a.CoreGroupParticipantMemberRiskProfileAnswerId.Value))
                    .ToListAsync();

                var edit = memberRiskProfileAnswers
                    .Where(a => sync.Data.MemberRiskProfileAnswers.Any(b => b.GroupParticipantMemberRiskProfileAnswerId == a.CoreGroupParticipantMemberRiskProfileAnswerId))
                    .ToList();
                
                foreach (var e in edit)
                {
                    var obj = sync.Data.MemberRiskProfileAnswers
                        .Where(a => a.GroupParticipantMemberRiskProfileAnswerId == e.CoreGroupParticipantMemberRiskProfileAnswerId)
                        .FirstOrDefault();

                    var data = _Mapper.Map(obj, e);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    _Context.Update(data);
                }

                var add = sync.Data.MemberRiskProfileAnswers
                    .Where(a => !memberRiskProfileAnswers.Any(b => b.CoreGroupParticipantMemberRiskProfileAnswerId == a.GroupParticipantMemberRiskProfileAnswerId))
                    .ToList();
                
                foreach (var a in add)
                {
                    var memberRiskProfileObj = memberRiskProfiles
                        .Where(x => x.CoreGroupParticipantMemberRiskProfileId == a.GroupParticipantMemberRiskProfileId)
                        .FirstOrDefault();

                    var data = _Mapper.Map<Data.Model.GroupParticipantMemberRiskProfileAnswer>(a);
                    data.GroupParticipantMemberRiskProfileId = memberRiskProfileObj.GroupParticipantMemberRiskProfileId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    _Context.Add(data);
                }
            }
            #endregion

            #region Member Beneficiaries
            if (sync.Data.MemberBeneficiaries is not null && sync.Data.MemberBeneficiaries.Count > 0)
            {
                dataAddOrChangeCount++;

                var memberIds = sync.Data.MemberBeneficiaries.Select(a => a.GroupParticipantMemberId).Distinct().ToList();
                var members = await _Context.Entity<Data.Model.GroupParticipantMember>()
                    .Where(a => a.GroupParticipantId == groupParticipantId && memberIds.Contains(a.CoreGroupParticipantMemberId.Value))
                    .AsNoTracking()
                    .ToListAsync();

                var memberBeneficiaryIds = sync.Data.MemberBeneficiaries.Select(a => a.GroupParticipantMemberBeneficiaryId).ToList();
                var memberBeneficiaries = await _Context.Entity<Data.Model.GroupParticipantMemberBeneficiary>()
                    .Where(a => a.GroupParticipantMember.GroupParticipantId == groupParticipantId && memberBeneficiaryIds.Contains(a.CoreGroupParticipantMemberBeneficiaryId.Value))
                    .ToListAsync();

                var edit = memberBeneficiaries
                    .Where(a => sync.Data.MemberBeneficiaries.Any(b => b.GroupParticipantMemberBeneficiaryId == a.CoreGroupParticipantMemberBeneficiaryId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.Data.MemberBeneficiaries
                        .Where(a => a.GroupParticipantMemberBeneficiaryId == e.CoreGroupParticipantMemberBeneficiaryId)
                        .FirstOrDefault();

                    e.UpdatedAt = DateTime.Now;
                    e.UpdatedBy = request.UserAccountId.ToString();
                    e.Name = obj.Name;
                    e.DateOfBirth = obj.DateOfBirth;
                    e.PlaceOfBirth = obj.PlaceOfBirth;
                    e.IdNumber = obj.IdNumber;
                    e.MvBeneficiaryRelation = obj.MvBeneficiaryRelation;
                    e.IsDeleted = obj.IsDeleted;

                    _Context.Update(e);
                }

                var add = sync.Data.MemberBeneficiaries
                    .Where(a => !memberBeneficiaries.Any(b => b.CoreGroupParticipantMemberBeneficiaryId == a.GroupParticipantMemberBeneficiaryId))
                    .ToList();

                foreach (var a in add)
                {
                    var memberObj = members
                        .Where(x => x.CoreGroupParticipantMemberId == a.GroupParticipantMemberId)
                        .FirstOrDefault();

                    var data = _Mapper.Map<Data.Model.GroupParticipantMemberBeneficiary>(a);
                    data.GroupParticipantMemberId = memberObj.GroupParticipantMemberId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    _Context.Add(data);
                }
            }
            #endregion

            #region Pics
            if (sync.Data.Pics is not null && sync.Data.Pics.Count > 0)
            {
                dataAddOrChangeCount++;

                var picIds = sync.Data.Pics.Select(a => a.GroupParticipantPicId).Distinct().ToList();
                var pics = await _Context.Entity<Data.Model.GroupParticipantPic>()
                    .Where(a => a.GroupParticipantId == groupParticipantId && picIds.Contains(a.CoreGroupParticipantPicId.Value))
                    .ToListAsync();

                var edit = pics
                    .Where(a => sync.Data.Pics.Any(b => b.GroupParticipantPicId == a.CoreGroupParticipantPicId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.Data.Pics
                        .Where(a => a.GroupParticipantPicId == e.CoreGroupParticipantPicId)
                        .FirstOrDefault();
                    var data = _Mapper.Map(obj, e);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    _Context.Update(data);
                }

                var add = sync.Data.Pics
                    .Where(a => !pics.Any(b => b.CoreGroupParticipantPicId == a.GroupParticipantPicId))
                    .ToList();

                foreach (var a in add)
                {
                    var data = _Mapper.Map<Data.Model.GroupParticipantPic>(a);
                    data.GroupParticipantId = groupParticipantId;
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

                var riskProfile = await _Context.Entity<Data.Model.GroupParticipantRiskProfile>()
                    .Where(a => a.GroupParticipantId == groupParticipantId && a.CoreGroupParticipantRiskProfileId == sync.Data.RiskProfile.GroupParticipantRiskProfileId)
                    .FirstOrDefaultAsync();

                if (riskProfile is not null)
                {
                    var data = _Mapper.Map(sync.Data.RiskProfile, riskProfile);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    if (sync.Data.RiskProfileAnswers is not null && sync.Data.RiskProfileAnswers.Any(a => a.GroupParticipantRiskProfileId == data.CoreGroupParticipantRiskProfileId))
                    {
                        var riskProfileAnswer = sync.Data.RiskProfileAnswers
                            .Where(a => a.GroupParticipantRiskProfileId == data.CoreGroupParticipantRiskProfileId)
                            .ToList();

                        var edit = data.GroupParticipantRiskProfileAnswer
                            .Where(a => riskProfileAnswer.Any(b => b.GroupParticipantRiskProfileAnswerId == a.CoreGroupParticipantRiskProfileAnswerId))
                            .ToList();

                        foreach (var e in edit)
                        {
                            var obj = riskProfileAnswer
                                .Where(a => a.GroupParticipantRiskProfileAnswerId == e.CoreGroupParticipantRiskProfileAnswerId)
                                .FirstOrDefault();

                            e.CoreRiskProfileQuestionId = obj.RiskProfileQuestionId;
                            e.RiskProfileQuestionText = obj.RiskProfileQuestionText;
                            e.CoreRiskProfileAnswerId = obj.RiskProfileAnswerId;
                            e.RiskProfileAnwserText = obj.RiskProfileAnwserText;
                            e.Score = obj.Score;

                            sync.Data.RiskProfileAnswers.Remove(obj);
                        }

                        var add = riskProfileAnswer
                            .Where(a => !data.GroupParticipantRiskProfileAnswer.Any(b => b.CoreGroupParticipantRiskProfileAnswerId == a.GroupParticipantRiskProfileAnswerId))
                            .ToList();

                        foreach (var a in add)
                        {
                            var obj = _Mapper.Map<Data.Model.GroupParticipantRiskProfileAnswer>(a);
                            obj.CreatedAt = DateTime.Now;
                            obj.CreatedBy = request.UserAccountId.ToString();

                            data.GroupParticipantRiskProfileAnswer.Add(obj);
                            sync.Data.RiskProfileAnswers.Remove(a);
                        }
                    }

                    _Context.Update(data);
                }
                else
                {
                    var data = _Mapper.Map<Data.Model.GroupParticipantRiskProfile>(sync.Data.RiskProfile);
                    data.GroupParticipantId = groupParticipantId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    if (sync.Data.RiskProfileAnswers is not null && sync.Data.RiskProfileAnswers.Any(a => a.GroupParticipantRiskProfileId == data.CoreGroupParticipantRiskProfileId))
                    {
                        foreach (var item in sync.Data.RiskProfileAnswers.Where(a => a.GroupParticipantRiskProfileId == data.CoreGroupParticipantRiskProfileId).ToList())
                        {
                            var obj = _Mapper.Map<Data.Model.GroupParticipantRiskProfileAnswer>(item);
                            obj.CreatedAt = DateTime.Now;
                            obj.CreatedBy = request.UserAccountId.ToString();

                            data.GroupParticipantRiskProfileAnswer.Add(obj);
                            sync.Data.RiskProfileAnswers.Remove(item);
                        }
                    }

                    _Context.Add(data);
                }
            }
            #endregion

            #region Risk Profile Answer
            if (sync.Data.RiskProfileAnswers is not null && sync.Data.RiskProfileAnswers.Count > 0)
            {
                dataAddOrChangeCount++;

                var riskProfile = await _Context.Entity<Data.Model.GroupParticipantRiskProfile>()
                    .Where(a => a.GroupParticipantId == groupParticipantId)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                var riskProfileAnswerIds = sync.Data.RiskProfileAnswers.Select(a => a.GroupParticipantRiskProfileAnswerId).Distinct().ToList();
                var riskProfileAnswers = await _Context.Entity<Data.Model.GroupParticipantRiskProfileAnswer>()
                    .Where(a => a.GroupParticipantRiskProfile.GroupParticipantId == groupParticipantId && riskProfileAnswerIds.Contains(a.CoreGroupParticipantRiskProfileAnswerId.Value))
                    .ToListAsync();

                var edit = riskProfileAnswers
                    .Where(a => sync.Data.RiskProfileAnswers.Any(b => b.GroupParticipantRiskProfileAnswerId == a.CoreGroupParticipantRiskProfileAnswerId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.Data.RiskProfileAnswers
                        .Where(a => a.GroupParticipantRiskProfileAnswerId == e.CoreGroupParticipantRiskProfileAnswerId)
                        .FirstOrDefault();
                    var data = _Mapper.Map(obj, e);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    _Context.Update(data);
                }

                var add = sync.Data.RiskProfileAnswers
                    .Where(a => !riskProfileAnswers.Any(b => b.CoreGroupParticipantRiskProfileAnswerId == a.GroupParticipantRiskProfileAnswerId))
                    .ToList();

                foreach (var a in add)
                {
                    var data = _Mapper.Map<Data.Model.GroupParticipantRiskProfileAnswer>(a);
                    data.GroupParticipantRiskProfileId = riskProfile.GroupParticipantRiskProfileId;
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = request.UserAccountId.ToString();

                    _Context.Add(data);
                }
            }
            #endregion

            #region Shareholder
            if (sync.Data.Shareholders is not null && sync.Data.Shareholders.Count > 0)
            {
                dataAddOrChangeCount++;

                var shareholderIds = sync.Data.Shareholders.Select(a => a.GroupParticipantShareholderId).Distinct().ToList();
                var shareholders = await _Context.Entity<Data.Model.GroupParticipantShareholder>()
                    .Where(a => a.GroupParticipantId == groupParticipantId && shareholderIds.Contains(a.CoreGroupParticipantShareholderId.Value))
                    .ToListAsync();

                var edit = shareholders
                    .Where(a => sync.Data.Shareholders.Any(b => b.GroupParticipantShareholderId == a.CoreGroupParticipantShareholderId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.Data.Shareholders.Where(a => a.GroupParticipantShareholderId == e.CoreGroupParticipantShareholderId).FirstOrDefault();
                    var data = _Mapper.Map(obj, e);
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = request.UserAccountId.ToString();

                    _Context.Update(data);
                }

                var add = sync.Data.Shareholders
                    .Where(a => !shareholders.Any(b => b.CoreGroupParticipantShareholderId == a.GroupParticipantShareholderId))
                    .ToList();

                foreach (var a in add)
                {
                    var data = _Mapper.Map<Data.Model.GroupParticipantShareholder>(a);
                    data.GroupParticipantId = groupParticipantId;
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

            result.Data = groupParticipantId;
            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Update Group Participant");
            result.Error("Failed Update Group Participant", ex.Message);
        }
        return result;
    }
}
