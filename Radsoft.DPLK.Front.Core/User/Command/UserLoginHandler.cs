using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.User.Command;

public class ParticipantStatusApiResponse
{
    public StatusApproval Status { get; set; }
}

internal class UserLoginHandler : IRequestHandler<UserLoginRequest, ObjectResponse<LoggedUserModel>>
{
    private readonly ILogger _Logger;
    private readonly IPasswordHasherHelper _PasswordHasherHelper;
    private readonly ITokenHelper _TokenHelper;
    private readonly IMediator _Mediator;
    private readonly IHttpRequestHelper _HttpRequestHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;
    private readonly ApplicationConfig _ApplicationConfig;

    public UserLoginHandler(
        ILogger<UserLoginHandler> logger,
        IPasswordHasherHelper passwordHasherHelper,
        ITokenHelper tokenHelper,
        IMediator mediator,
        IHttpRequestHelper httpRequestHelper,
        IUnitOfWork<ApplicationDBContext> context,
        IOptions<ApplicationConfig> applicationConfigOptions
        )
    {
        _Logger = logger;
        _PasswordHasherHelper = passwordHasherHelper;
        _TokenHelper = tokenHelper;
        _Mediator = mediator;
        _HttpRequestHelper = httpRequestHelper;
        _Context = context;
        _ApplicationConfig = applicationConfigOptions.Value;
    }

    public async Task<ObjectResponse<LoggedUserModel>> Handle(UserLoginRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<LoggedUserModel> result = new();
        try
        {
            var config = await _Mediator.Send(new GetConfigSettingRequest());
            if (!config.Succeeded)
                throw new Exception("Failed Get Setting Config", new Exception(config.GetErrorMessage()));

            var userAccount = await _Context.Entity<Data.Model.UserAccount>()
                .Where(a => a.Email.Trim().Equals(request.Username))
                .FirstOrDefaultAsync();

            if (userAccount is null)
            {
                result.NotFound($"User dengan email '{request.Username}' tidak ditemukan!");
                return result;
            }

            if (!userAccount.Active)
            {
                result.Forbidden($"User tidak aktif, harap hubungi administrator untuk verifikasi!");
                return result;
            }

            if (userAccount.Locked)
            {
                result.Forbidden($"User terkunci, harap hubungi administrator untuk membukanya!");
                return result;
            }

            var passwordHash = _PasswordHasherHelper.Hash(request.Password);
            if (!_PasswordHasherHelper.Verify(request.Password, userAccount.PasswordHash))
            {
                result.Forbidden("Login gagal, password harap diperiksa kembali!");

                if (config.Data.MaxLoginRetry > 0)
                {
                    userAccount.AccessFailedCount++;

                    if (userAccount.AccessFailedCount > config.Data.MaxLoginRetry)
                    {
                        userAccount.Locked = true;
                        userAccount.UpdatedAt = DateTime.Now;
                        userAccount.UpdatedBy = userAccount.UserAccountId.ToString();
                        result.Forbidden($"User telah terkunci, hubungi administrator untuk membukanya!");
                    }
                    else
                        result.Forbidden($"Login gagal, password harap diperiksa kembali.{Environment.NewLine}Retry {userAccount.AccessFailedCount} of {config.Data.MaxLoginRetry}");

                    await _Context.UpdateSave(userAccount);
                }

                return result;
            }

            var token = Guid.NewGuid();
            var status = StatusApproval.None;
            var participantType = ParticipantType.None;
            
            Data.Model.MapUserAccountParticipant mapUserAccountParticipant = null;

            if (userAccount.Role != (int)UserRole.Administrator)
            {
                mapUserAccountParticipant = await _Context.Entity<Data.Model.MapUserAccountParticipant>()
                    .Where(a => a.UserAccountId == userAccount.UserAccountId)
                    .FirstOrDefaultAsync();

                if (mapUserAccountParticipant is not null)
                {
                    status = Enum.Parse<StatusApproval>(mapUserAccountParticipant.StatusParticipant, true);
                    participantType = Enum.Parse<ParticipantType>(mapUserAccountParticipant.ParticipantType, true);

                    if (status == StatusApproval.ProcessApproval || status == StatusApproval.ProcessApprovalEdit)
                    {
                        var apiPath = _ApplicationConfig.Integration.Core.Endpoint.ParticipantStatus;
                        apiPath = apiPath.Replace("{participantType}", mapUserAccountParticipant.ParticipantType);
                        apiPath = apiPath.Replace("{participantId}", $"{mapUserAccountParticipant.ParticipantId}");

                        var resParticipantStatus = _HttpRequestHelper.Response(
                            await _HttpRequestHelper.DoRequest<ObjectResponse<ParticipantStatusApiResponse>>(
                                httpMethod: HttpMethod.Get,
                                token: null,
                                url: $"{_ApplicationConfig.Integration.Core.ApiUrl}{apiPath}",
                                paramBody: null,
                                additionalHeaders: new Dictionary<string, string>
                                {
                                    [_ApplicationConfig.Integration.Core.ApiTokenKeyName] = _ApplicationConfig.Integration.Core.ApiTokenKeyValue
                                }
                            )
                        );

                        if (!resParticipantStatus.Succeeded)
                        {
                            result.Error($"Failed Get Participant Status :: {resParticipantStatus.Message}", resParticipantStatus.Description);
                            return result;
                        }

                        if (status == StatusApproval.ProcessApprovalEdit)
                        {
                            var participantChangeRequest = await _Context.Entity<Data.Model.ParticipantChangeRequest>()
                                .Where(a => a.CoreParticipantId == mapUserAccountParticipant.ParticipantId && a.ParticipantType == mapUserAccountParticipant.ParticipantType && a.Status == StatusApproval.ProcessApprovalEdit.ToString())
                                .FirstOrDefaultAsync();

                            if (participantChangeRequest is not null)
                            {
                                participantChangeRequest.UpdatedAt = DateTime.Now;
                                participantChangeRequest.UpdatedBy = userAccount.UserAccountId.ToString();
                                participantChangeRequest.Status = resParticipantStatus.Data.Status.ToString();
                                _Context.Update(participantChangeRequest);
                            }
                        }

                        mapUserAccountParticipant.StatusParticipant = resParticipantStatus.Data.Status.ToString();
                        _Context.Update(mapUserAccountParticipant);

                        status = resParticipantStatus.Data.Status;
                    }

                    if (userAccount.Role == (int)UserRole.Candidate && (status == StatusApproval.Active || status == StatusApproval.ActiveEdit))
                        userAccount.Role = (int)UserRole.Participant;
                }
                else
                    status = StatusApproval.Draft;
            }

            var loggedUserInfo = new LoggedUserInfoModel
            {
                UserAccountId = userAccount.UserAccountId,
                Role = (UserRole)userAccount.Role,
                Email = userAccount.Email,
                ParticipantName = string.Empty,
                CompanyName = string.Empty,
                StatusParticipant = status,
                IsPic = mapUserAccountParticipant?.IsPic ?? false,
                ParticipantType = participantType,
                CoreParticipantId = participantType == ParticipantType.Individu ? (mapUserAccountParticipant?.ParticipantId ?? 0) : 0,
                CoreGroupParticipantId = participantType == ParticipantType.Group ? (mapUserAccountParticipant?.ParticipantId ?? 0) : 0,
                CoreGroupParticipantMemberId = participantType == ParticipantType.Group ? (mapUserAccountParticipant?.ParticipantMemberId ?? 0) : 0,
                CoreProductId = 0,
                ProductCode = string.Empty,
                ProductName = string.Empty,
                ParticipantId = Guid.Empty,
                GroupParticipantId = Guid.Empty,
                GroupParticipantMemberId = Guid.Empty,
                CoreOrganizationId = 0,
                OrganizationName = string.Empty
            };

            if (loggedUserInfo.Role == UserRole.Participant)
            {
                if (loggedUserInfo.ParticipantType == ParticipantType.Individu && loggedUserInfo.CoreParticipantId != 0)
                {
                    var obj = await _Context.Entity<Data.Model.Participant>()
                        .Where(a => a.CoreParticipantId == loggedUserInfo.CoreParticipantId)
                        .AsNoTracking()
                        .Select(a => new
                        {
                            a.ParticipantId,
                            a.CoreProductId,
                            a.Name,
                            a.CompanyName,
                            a.CoreOrganizationId
                        })
                        .FirstOrDefaultAsync();

                    loggedUserInfo.ParticipantId = obj.ParticipantId;
                    loggedUserInfo.CoreProductId = obj.CoreProductId ?? 0;
                    loggedUserInfo.ParticipantName = obj.Name;
                    loggedUserInfo.CompanyName = obj.CompanyName;
                    loggedUserInfo.CoreOrganizationId = obj.CoreOrganizationId ?? 0;
                }

                if (loggedUserInfo.ParticipantType == ParticipantType.Group && loggedUserInfo.IsPic && loggedUserInfo.CoreGroupParticipantId != 0 && loggedUserInfo.CoreGroupParticipantMemberId != 0)
                {
                    var obj = await _Context.Entity<Data.Model.GroupParticipantPic>()
                        .Join(
                            _Context.Entity<Data.Model.GroupParticipant>(),
                            a => a.GroupParticipantId,
                            b => b.GroupParticipantId,
                            (a, b) => new
                            {
                                a.CoreGroupParticipantId,
                                a.CoreGroupParticipantPicId,
                                a.GroupParticipantId,
                                a.GroupParticipantPicId,
                                b.CoreProductId,
                                a.Name,
                                CompanyName = b.Name,
                                b.CoreOrganizationId
                            }
                        )
                        .Where(a =>
                            a.CoreGroupParticipantId == loggedUserInfo.CoreGroupParticipantId &&
                            a.CoreGroupParticipantPicId == loggedUserInfo.CoreGroupParticipantMemberId
                        )
                        .AsNoTracking()
                        .Select(a => new
                        {
                            a.GroupParticipantId,
                            a.GroupParticipantPicId,
                            a.CoreProductId,
                            a.Name,
                            a.CompanyName,
                            a.CoreOrganizationId
                        })
                        .FirstOrDefaultAsync();

                    loggedUserInfo.GroupParticipantId = obj.GroupParticipantId;
                    loggedUserInfo.GroupParticipantMemberId = obj.GroupParticipantPicId;
                    loggedUserInfo.CoreProductId = obj.CoreProductId ?? 0;
                    loggedUserInfo.ParticipantName = obj.Name;
                    loggedUserInfo.CompanyName = obj.CompanyName;
                    loggedUserInfo.CoreOrganizationId = obj.CoreOrganizationId ?? 0;
                }

                if (loggedUserInfo.ParticipantType == ParticipantType.Group && !loggedUserInfo.IsPic && loggedUserInfo.CoreGroupParticipantId != 0 && loggedUserInfo.CoreGroupParticipantMemberId != 0)
                {
                    var obj = await _Context.Entity<Data.Model.GroupParticipantMember>()
                        .Join(
                            _Context.Entity<Data.Model.GroupParticipant>(),
                            a => a.GroupParticipantId,
                            b => b.GroupParticipantId,
                            (a, b) => new
                            {
                                a.CoreGroupParticipantId,
                                a.CoreGroupParticipantMemberId,
                                a.GroupParticipantId,
                                a.GroupParticipantMemberId,
                                b.CoreProductId,
                                a.Name,
                                CompanyName = b.Name,
                                b.CoreOrganizationId
                            }
                        )
                        .Where(a =>
                            a.CoreGroupParticipantId == loggedUserInfo.CoreGroupParticipantId &&
                            a.CoreGroupParticipantMemberId == loggedUserInfo.CoreGroupParticipantMemberId
                        )
                        .AsNoTracking()
                        .Select(a => new
                        {
                            a.GroupParticipantId,
                            a.GroupParticipantMemberId,
                            a.CoreProductId,
                            a.Name,
                            a.CompanyName,
                            a.CoreOrganizationId
                        })
                        .FirstOrDefaultAsync();

                    loggedUserInfo.GroupParticipantId = obj.GroupParticipantId;
                    loggedUserInfo.GroupParticipantMemberId = obj.GroupParticipantMemberId;
                    loggedUserInfo.CoreProductId = obj.CoreProductId ?? 0;
                    loggedUserInfo.ParticipantName = obj.Name;
                    loggedUserInfo.CompanyName = obj.CompanyName;
                    loggedUserInfo.CoreOrganizationId = obj.CoreOrganizationId ?? 0;
                }

            }

            if (loggedUserInfo.CoreOrganizationId != 0)
            {
                loggedUserInfo.OrganizationName = await _Context.Entity<Data.Model.Organization>()
                    .Where(a => a.CoreOrganizationId == loggedUserInfo.CoreOrganizationId)
                    .Select(a => a.OrganizationName)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
            }

            if (loggedUserInfo.CoreProductId != 0)
            {
                var objProduct = await _Context.Entity<Data.Model.Product>()
                    .Where(a => a.CoreProductId == loggedUserInfo.CoreProductId)
                    .Select(a => new
                    {
                        a.Code,
                        a.Name
                    })
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                loggedUserInfo.ProductCode = objProduct?.Code ?? string.Empty;
                loggedUserInfo.ProductName = objProduct?.Name ?? string.Empty;
            }

            var generateToken = _TokenHelper.GenerateToken(new LoggedUserModel
            {
                User = loggedUserInfo,
                ExpiredAt = DateTime.MinValue,
                RawToken = string.Empty,
                RefreshToken = token.ToString(),
            });

            if (!generateToken.Succeeded)
            {
                result = generateToken;
                return result;
            }

            userAccount.Token = token;
            userAccount.AccessFailedCount = 0;
            userAccount.Locked = false;
            userAccount.UpdatedAt = DateTime.Now;
            userAccount.UpdatedBy = userAccount.UserAccountId.ToString();

            _Context.Update(userAccount);

            var update = await _Context.Commit();
            if (update.Success)
            {
                result.Data = generateToken.Data;
                result.OK();

                if (mapUserAccountParticipant != null && userAccount.Role == (int)UserRole.Participant)
                {
                    List<string> repositoryModuls = [];
                    long coreParticipantId = 0;
                    Guid participantId = Guid.Empty;

                    if (mapUserAccountParticipant.ParticipantType == ParticipantType.Individu.ToString())
                    {
                        repositoryModuls = 
                        [
                            ParticipantKelengkapanDokumen.Participant_Formulir_Pendaftaran.ToString(),
                            ParticipantKelengkapanDokumen.Participant_Salinan_KTP.ToString(),
                            ParticipantKelengkapanDokumen.Participant_Salinan_Kartu_Keluarga.ToString(),
                            ParticipantKelengkapanDokumen.Participant_Buku_Tabungan.ToString(),
                            ParticipantKelengkapanDokumen.Participant_Salinan_NPWP.ToString()
                        ];

                        coreParticipantId = loggedUserInfo.CoreParticipantId;
                        participantId = loggedUserInfo.ParticipantId;

                        _Mediator.Enqueue($"User '{userAccount.Email}' Sync Contribution History Individu", new UpdateContributionHistoryIndividuRequest
                        {
                            Id = mapUserAccountParticipant.ParticipantId ?? 0,
                            UserAccountId = userAccount.UserAccountId
                        });

                        _Mediator.Enqueue($"User '{userAccount.Email}' Sync Fund Position Individu", new UpdateFundPositionIndividuRequest
                        {
                            Id = mapUserAccountParticipant.ParticipantId ?? 0,
                            UserAccountId = userAccount.UserAccountId
                        });

                        _Mediator.Enqueue($"User '{userAccount.Email}' Sync Participant", new UpdateParticipantRequest
                        {
                            CoreParticipantId = coreParticipantId,
                            UserAccountId = userAccount.UserAccountId
                        });

                    }
                    else if (mapUserAccountParticipant.ParticipantType == ParticipantType.Group.ToString())
                    {
                        if (mapUserAccountParticipant.IsPic)
                        {
                            repositoryModuls =
                            [
                                GroupParticipantKelengkapanDokumen.GroupParticipant_Formulir_Pendaftaran.ToString(),
                                GroupParticipantKelengkapanDokumen.GroupParticipant_Salinan_Akta_Pendirian.ToString(),
                                GroupParticipantKelengkapanDokumen.GroupParticipant_Salinan_Surat_Izin_Usaha.ToString(),
                                GroupParticipantKelengkapanDokumen.GroupParticipant_Salinan_AD_ART_Perusahaan.ToString(),
                                GroupParticipantKelengkapanDokumen.GroupParticipant_Salinan_NPWP.ToString(),
                                GroupParticipantKelengkapanDokumen.GroupParticipant_Salinan_Kartu_Identitas.ToString()
                            ];

                            coreParticipantId = loggedUserInfo.CoreGroupParticipantId;
                            participantId = loggedUserInfo.GroupParticipantId;

                            _Mediator.Enqueue($"User '{userAccount.Email}' Sync Contribution History All Member", new UpdateContributionHistoryGroupPicRequest
                            {
                                Id = mapUserAccountParticipant.ParticipantId ?? 0,
                                UserAccountId = userAccount.UserAccountId
                            });

                            _Mediator.Enqueue($"User '{userAccount.Email}' Sync Fund Position All Member", new UpdateFundPositionGroupPicRequest
                            {
                                Id = mapUserAccountParticipant.ParticipantId ?? 0,
                                UserAccountId = userAccount.UserAccountId
                            });

                            _Mediator.Enqueue($"User '{userAccount.Email}' Sync Group Participant", new UpdateGroupParticipantRequest
                            {
                                CoreGroupParticipantId = coreParticipantId,
                                UserAccountId = userAccount.UserAccountId
                            });
                        }
                        else
                        {
                            repositoryModuls =
                            [
                                GroupParticipantMemberKelengkapanDokumen.GroupParticipantMember_Salinan_KTP.ToString(),
                                GroupParticipantMemberKelengkapanDokumen.GroupParticipantMember_Salinan_NPWP.ToString(),
                                GroupParticipantMemberKelengkapanDokumen.GroupParticipantMember_Salinan_Kartu_Keluarga.ToString(),
                                GroupParticipantMemberKelengkapanDokumen.GroupParticipantMember_Salinan_Buku_Tabungan.ToString()
                            ];

                            coreParticipantId = loggedUserInfo.CoreGroupParticipantMemberId;
                            participantId = loggedUserInfo.GroupParticipantMemberId;

                            _Mediator.Enqueue($"User '{userAccount.Email}' Sync Contribution History Member", new UpdateContributionHistoryGroupMemberRequest
                            {
                                Id = mapUserAccountParticipant.ParticipantId ?? 0,
                                UserAccountId = userAccount.UserAccountId
                            });

                            _Mediator.Enqueue($"User '{userAccount.Email}' Sync Fund Position Member", new UpdateFundPositionGroupMemberRequest
                            {
                                Id = mapUserAccountParticipant.ParticipantId ?? 0,
                                UserAccountId = userAccount.UserAccountId
                            });

                            _Mediator.Enqueue($"User '{userAccount.Email}' Sync Group Participant Member", new UpdateGroupParticipantMemberFromCoreRequest
                            {
                                CoreGroupParticipantMemberId = coreParticipantId,
                                UserAccountId = userAccount.UserAccountId
                            });
                        }
                    }

                    if (repositoryModuls.Count > 0)
                    {
                        string member = participantType == ParticipantType.Group && !mapUserAccountParticipant.IsPic ? "Member" : string.Empty;

                        _Mediator.Enqueue($"User '{userAccount.Email}' Sync Repository {mapUserAccountParticipant.ParticipantType} {member}", new UpdateRepositoryRequest
                        {
                            Moduls = repositoryModuls,
                            IsPic = mapUserAccountParticipant.IsPic,
                            ParticipantId = participantId,
                            CoreParticipantId = coreParticipantId,
                            ParticipantType = participantType,
                            UserAccountId = userAccount.UserAccountId
                        });
                    }
                }
            }
            else
                result.BadRequest(update.ex.Message);
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Login User => {request}", request);
            result.Error("Failed Login User", ex.Message);
        }
        return result;
    }
}
