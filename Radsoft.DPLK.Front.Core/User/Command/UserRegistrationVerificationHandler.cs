using Microsoft.EntityFrameworkCore;


namespace Radsoft.DPLK.Front.Core.User.Command;

internal class UserRegistrationVerificationHandler : IRequestHandler<UserRegistrationVerificationRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IFluentEmailHelper _FluentEmailHelper;
    private readonly IMediator _Mediator;
    private readonly IPasswordHasherHelper _PasswordHasherHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UserRegistrationVerificationHandler(
        ILogger<UserRegistrationVerificationHandler> logger,
        IFluentEmailHelper fluentEmailHelper,
        IMediator mediator,
        IPasswordHasherHelper passwordHasherHelper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _FluentEmailHelper = fluentEmailHelper;
        _Mediator = mediator;
        _PasswordHasherHelper = passwordHasherHelper;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(UserRegistrationVerificationRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var config = await _Mediator.Send(new GetConfigSettingRequest());

            var data = await _Context.Entity<Data.Model.UserRegistration>()
                .Where(a => a.UserRegistrationId == request.UserRegistrationId)
                .FirstOrDefaultAsync();

            #region Send Email Notification
            string messageBody = request.IsVerified ?
                "Registrasi akun anda telah di verifikasi, harap lakukan login dengan akun yang sudah di daftarkan" :
                "Registrasi akun anda ditolak, mohon hubungi kami untuk informasi lebih lanjut ";

            var emailInit = await _FluentEmailHelper.Initialize("DPLK Notification");
            var emailSend = await emailInit
                .To(data.Email)
                .Subject("Verification DPLK Account")
                .Body(messageBody)
                .SendAsync();

            if (!emailSend.Successful)
            {
                result.Error("Something went wrong while send email", string.Join(",", emailSend.ErrorMessages));
                return result;
            }
            #endregion

            if (request.IsVerified && data.ParticipantType == ParticipantType.Individu.ToString())
            {
                var userAccount = await _Context.Entity<Data.Model.UserAccount>()
                    .Where(a => a.Email == data.Email)
                    .FirstOrDefaultAsync();

                userAccount.Locked = false;
                userAccount.Active = true;
                userAccount.UpdatedAt = DateTime.Now;
                userAccount.UpdatedBy = request.UserAccountId.ToString();

                _Context.Update(userAccount);
            }
            else if (request.IsVerified && data.ParticipantType == ParticipantType.Group.ToString())
            {
                var userAccount = new Data.Model.UserAccount
                {
                    CreatedAt = DateTime.Now,
                    CreatedBy = request.UserAccountId.ToString(),
                    UserAccountId = Guid.NewGuid(),
                    Role = (int)UserRole.Participant,
                    Email = data.Email,
                    PasswordHash = _PasswordHasherHelper.Hash(config.Data.PasswordDefault),
                    AccessFailedCount = 0,
                    Locked = false,
                    Active = true
                };

                _Context.Add(userAccount);
            }

            data.Status = request.IsVerified ? StatusApproval.Verificated.ToString() : StatusApproval.Rejected.ToString();
            data.UpdatedAt = DateTime.Now;
            data.UpdatedBy = request.UserAccountId.ToString();

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _Mediator.Enqueue($"User Verification :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Something went wrong while commit", commit.Message);
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed User Verification");
            result.Error("Failed User Verification", ex.Message);
        }
        return result;
    }
}
