using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetUserRegistrationByIdRequest : IRequest<ObjectResponse<UserRegistrationResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetUserRegistrationByIdHandler : IRequestHandler<GetUserRegistrationByIdRequest, ObjectResponse<UserRegistrationResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetUserRegistrationByIdHandler(
        ILogger<GetUserRegistrationByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<UserRegistrationResponse>> Handle(GetUserRegistrationByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<UserRegistrationResponse> result = new ObjectResponse<UserRegistrationResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.UserRegistration>()
                .Where(d => d.UserRegistrationId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<UserRegistrationResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.UserRegistration {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail UserRegistration {request}", request.Id);
            result.Error("Failed Get Detail UserRegistration", ex.Message);
        }
        return result;
    }
}

