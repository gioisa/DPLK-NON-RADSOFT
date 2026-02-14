
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

internal class UserRegistrationIndividuHandler : IRequestHandler<UserRegistrationIndividuRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IPasswordHasherHelper _PasswordHasherHelper;
    private readonly IValidateHelper _ValidateHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UserRegistrationIndividuHandler(
        ILogger<UserRegistrationIndividuHandler> logger,
        IMediator mediator,
        IPasswordHasherHelper passwordHasherHelper,
        IValidateHelper validateHelper,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Mediator = mediator;
        _PasswordHasherHelper = passwordHasherHelper;
        _ValidateHelper = validateHelper;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(UserRegistrationIndividuRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var checkDplkCore = await _Mediator.Send(new GetUserRegistrationCheckIndividuRequest
            {
                Email = request.Email
            });

            if (!checkDplkCore.Succeeded)
                return checkDplkCore;

            #region Validasi
            var passwordValidasi = await _ValidateHelper.Password(request.Password);
            if (!passwordValidasi.Success)
            {
                result.BadRequest(passwordValidasi.Message);
                return result;
            }

            var checkRegistration = await _Context.Entity<Data.Model.UserRegistration>()
                .Where(a => a.Email.Trim().ToLower() == request.Email.Trim().ToLower())
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (checkRegistration is not null)
            {
                if (checkRegistration.ParticipantType == ParticipantType.Group.ToString())
                {
                    result.BadRequest("Email anda sudah terdaftar sebagai DPLK Perusahaan!");
                    return result;
                }

                if (checkRegistration.Status == StatusApproval.Unverificated.ToString())
                {
                    result.BadRequest("Email anda sudah terdaftar, harap hubungi admin agar dapat di verifikasi!");
                    return result;
                }

                if (checkRegistration.Status == StatusApproval.Verificated.ToString())
                {
                    result.BadRequest("Email anda sudah terdaftar dan di verifikasi, harap kembali ke halaman login");
                    return result;
                }
            }
            #endregion

            var passwordHash = _PasswordHasherHelper.Hash(request.Password);

            _Context.Add(new Data.Model.UserRegistration
            {
                CreatedAt = DateTime.Now,
                CreatedBy = Guid.Empty.ToString(),
                UserRegistrationId = Guid.NewGuid(),
                ParticipantType = ParticipantType.Individu.ToString(),
                Email = request.Email,
                Status = StatusApproval.Unverificated.ToString()
            });

            Guid userAccountId = Guid.NewGuid();

            _Context.Add(new Data.Model.UserAccount
            {
                CreatedAt = DateTime.Now,
                CreatedBy = userAccountId.ToString(),
                UserAccountId = userAccountId,
                Role = (int)UserRole.Candidate,
                Email = request.Email,
                PasswordHash = passwordHash,
                AccessFailedCount = 0,
                Locked = true,
                Active = false
            });

            var commit = await _Context.Commit();
            if (commit.Success)
                result.OK();
            else
                result.Error($"Error while commit :: {commit.Message}", commit.ex.Message);
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed User Registration Individu : {request}", request);
            result.Error("Failed User Registration Individu", ex.Message);
        }
        return result;
    }
}
