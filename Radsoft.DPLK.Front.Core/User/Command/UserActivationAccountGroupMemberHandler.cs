using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

internal class UserActivationAccountGroupMemberHandler : IRequestHandler<UserActivationAccountGroupMemberRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IValidateHelper _ValidateHelper;
    private readonly IPasswordHasherHelper _PasswordHasherHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UserActivationAccountGroupMemberHandler(
        ILogger<UserActivationAccountGroupMemberHandler> logger,
        IValidateHelper validateHelper,
        IPasswordHasherHelper passwordHasherHelper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _ValidateHelper = validateHelper;
        _PasswordHasherHelper = passwordHasherHelper;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(UserActivationAccountGroupMemberRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            #region Check
            var check = await _Context.Entity<Data.Model.MapUserAccountParticipant>()
                .Where(a =>
                    a.ParticipantId == request.ParticipantGroupId &&
                    a.ParticipantMemberId == request.ParticipantMemberId &&
                    a.ParticipantType == ParticipantType.Group.ToString() &&
                    a.IsPic == false &&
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


            Guid? dataId = await _Context.Entity<Data.Model.GroupParticipantMember>()
                .Where(a => a.CoreGroupParticipantId == request.ParticipantGroupId && a.CoreGroupParticipantMemberId == request.ParticipantMemberId)
                .AsNoTracking()
                .Select(a => a.GroupParticipantMemberId)
                .FirstOrDefaultAsync();

            var password = _PasswordHasherHelper.Hash(request.Password);

            _Context.Add(new Data.Model.UserAccount
            {
                CreatedAt = DateTime.Now,
                CreatedBy = Guid.Empty.ToString(),
                UserAccountId = Guid.NewGuid(),
                Role = (int)UserRole.Participant,
                Email = request.Email,
                PasswordHash = password,
                AccessFailedCount = 0,
                Locked = false,
                Active = true,
                MapUserAccountParticipant = new Data.Model.MapUserAccountParticipant
                {
                    CreatedAt = DateTime.Now,
                    CreatedBy = Guid.Empty.ToString(),
                    DataParticipantId = dataId,
                    ParticipantId = request.ParticipantGroupId,
                    ParticipantMemberId = request.ParticipantMemberId,
                    ParticipantType = ParticipantType.Group.ToString(),
                    IsPic = false,
                    StatusParticipant = request.Status
                }
            });

            var commit = await _Context.Commit();
            if (commit.Success)
                result.OK();
            else
                result.Error($"Error while commit at User Activation Account Group Member :: {commit.Message}", commit.ex.Message);
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed User Activation Account Group Member {request}", request);
            result.Error("Failed User Activation Account Group Member", ex.Message);
        }
        return result;
    }
}
