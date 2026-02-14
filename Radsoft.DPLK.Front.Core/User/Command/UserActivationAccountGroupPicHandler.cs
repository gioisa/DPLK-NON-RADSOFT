using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

internal class UserActivationAccountGroupPicHandler : IRequestHandler<UserActivationAccountGroupPicRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IValidateHelper _ValidateHelper;
    private readonly IPasswordHasherHelper _PasswordHasherHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UserActivationAccountGroupPicHandler(
        ILogger<UserActivationAccountGroupPicHandler> logger,
        IMediator mediator,
        IValidateHelper validateHelper,
        IPasswordHasherHelper passwordHasherHelper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _ValidateHelper = validateHelper;
        _PasswordHasherHelper = passwordHasherHelper;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(UserActivationAccountGroupPicRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            #region Check
            var check = await _Context.Entity<Data.Model.MapUserAccountParticipant>()
                .Where(a =>
                    a.ParticipantId == request.ParticipantGroupId &&
                    a.ParticipantMemberId == request.ParticipantPicId &&
                    a.ParticipantType == ParticipantType.Group.ToString() &&
                    a.IsPic == true &&
                    a.UserAccount != null
                )
                .AsNoTracking()
                .AnyAsync();

            if (check)
            {
                result.BadRequest("Proses tidak dapat dilakukan. User sudah aktif, harap hubungi admin untuk keterangan lebih lanjut!");
                return result;
            }
            #endregion

            #region Validate Password
            var validatePassword = await _ValidateHelper.Password(request.Password);
            if (!validatePassword.Success)
            {
                result.BadRequest(validatePassword.Message);
                return result;
            }
            #endregion

            Guid userAccountId = Guid.NewGuid();

            #region Sync Data
            var sync = await _Mediator.Send(new UpdateGroupParticipantRequest
            {
                CoreGroupParticipantId = request.ParticipantGroupId,
                UserAccountId = userAccountId
            });

            if (!sync.Succeeded)
            {
                result.BadRequest(sync.GetErrorMessage());
                return result;
            }
            #endregion

            var password = _PasswordHasherHelper.Hash(request.Password);

            _Context.Add(new Data.Model.UserAccount
            {
                CreatedAt = DateTime.Now,
                CreatedBy = Guid.Empty.ToString(),
                UserAccountId = userAccountId,
                Role = (int)UserRole.Participant,
                Email = request.PicEmail,
                PasswordHash = password,
                AccessFailedCount = 0,
                Locked = false,
                Active = true,
                MapUserAccountParticipant = new Data.Model.MapUserAccountParticipant
                {
                    CreatedAt = DateTime.Now,
                    CreatedBy = Guid.Empty.ToString(),
                    DataParticipantId = sync.Data,
                    ParticipantId = request.ParticipantGroupId,
                    ParticipantMemberId = request.ParticipantPicId,
                    ParticipantType = ParticipantType.Group.ToString(),
                    IsPic = true,
                    StatusParticipant = request.Status
                }
            });

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(userAccountId, commit.log));
                result.OK();
            }
            else
                result.Error($"Error while commit at User Activation Account Group Pic :: {commit.Message}", commit.ex.Message);
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed User Activation Account Group Pic {request}", request);
            result.Error("Failed User Activation Account Group Pic", ex.Message);
        }
        return result;
    }
}
