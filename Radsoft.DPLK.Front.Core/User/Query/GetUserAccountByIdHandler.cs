using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetUserAccountByIdRequest : IRequest<ObjectResponse<UserAccountResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetUserAccountByIdHandler : IRequestHandler<GetUserAccountByIdRequest, ObjectResponse<UserAccountResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetUserAccountByIdHandler(
        ILogger<GetUserAccountByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<UserAccountResponse>> Handle(GetUserAccountByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<UserAccountResponse> result = new ObjectResponse<UserAccountResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.UserAccount>()
                .Where(d => d.UserAccountId == request.Id)
                .Select(a => new Data.Model.UserAccount
                {
                    UserAccountId = a.UserAccountId,
                    AccessFailedCount = a.AccessFailedCount,
                    Active = a.Active,
                    CreatedAt = a.CreatedAt,
                    CreatedBy = a.CreatedBy,
                    Email = a.Email,
                    Locked = a.Locked,
                    UpdatedAt = a.UpdatedAt,
                    UpdatedBy = a.UpdatedBy
                })
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<UserAccountResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.UserAccount {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail UserAccount {request}", request.Id);
            result.Error("Failed Get Detail UserAccount", ex.Message);
        }
        return result;
    }
}

