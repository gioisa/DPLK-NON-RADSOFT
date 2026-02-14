using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetUserPasswordByIdRequest : IRequest<ObjectResponse<UserPasswordResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetUserPasswordByIdHandler : IRequestHandler<GetUserPasswordByIdRequest, ObjectResponse<UserPasswordResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetUserPasswordByIdHandler(
        ILogger<GetUserPasswordByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<UserPasswordResponse>> Handle(GetUserPasswordByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<UserPasswordResponse> result = new ObjectResponse<UserPasswordResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.UserPassword>()
                .Where(d => d.UserPasswordId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<UserPasswordResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.UserPassword {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail UserPassword {request}", request.Id);
            result.Error("Failed Get Detail UserPassword", ex.Message);
        }
        return result;
    }
}

