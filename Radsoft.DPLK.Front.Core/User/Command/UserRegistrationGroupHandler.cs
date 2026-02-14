using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

public class UserRegistrationGroupHandler : IRequestHandler<UserRegistrationGroupRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UserRegistrationGroupHandler(
        ILogger<UserRegistrationGroupHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(UserRegistrationGroupRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var checkDplkCore = await _Mediator.Send(new GetUserRegistrationCheckGroupRequest
            {
                Email = request.Email
            });

            if (!checkDplkCore.Succeeded)
                return checkDplkCore;

            #region Check
            var check = await _Context.Entity<Data.Model.UserRegistration>()
                .Where(a => a.Email.Trim().ToLower() == request.Email.Trim().ToLower())
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (check is not null)
            {
                if (check.ParticipantType == ParticipantType.Individu.ToString())
                {
                    result.BadRequest("Email anda sudah terdaftar sebagai DPLK Individu!");
                    return result;
                }

                if (check.PhoneNumber != request.PicPhoneNumber)
                {
                    result.BadRequest("proses tidak dapat dilakukan, harap masukan phone number yang sesuai!");
                    return result;
                }

                if (check.Status == StatusApproval.Unverificated.ToString())
                {
                    result.BadRequest("Email anda sudah terdaftar, harap hubungi admin agar dapat di verifikasi!");
                    return result;
                }

                if (check.Status == StatusApproval.Verificated.ToString())
                {
                    result.BadRequest("Email anda sudah terdaftar dan di verifikasi, harap kembali ke halaman login");
                    return result;
                }
            }
            #endregion

            _Context.Add(new Data.Model.UserRegistration
            {
                CreatedAt = DateTime.Now,
                CreatedBy = Guid.Empty.ToString(),
                UserRegistrationId = Guid.NewGuid(),
                ParticipantType = ParticipantType.Group.ToString(),
                Email = request.Email,
                CompanyName = request.CompanyName,
                FullName = request.PicName,
                PhoneNumber = request.PicPhoneNumber,
                Status = StatusApproval.Unverificated.ToString()
            });

            var commit = await _Context.Commit();
            if (commit.Success)
                result.OK();
            else
                result.Error($"Error while commit :: {commit.Message}", commit.ex.Message);
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed User Registration Group : {request}", request);
            result.Error("Failed User Registration Group", ex.Message);
        }
        return result;
    }
}
