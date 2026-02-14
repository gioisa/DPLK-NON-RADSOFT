using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetActuarialByIdRequest : IRequest<ObjectResponse<ActuarialResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetActuarialByIdHandler : IRequestHandler<GetActuarialByIdRequest, ObjectResponse<ActuarialResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetActuarialByIdHandler(
        ILogger<GetActuarialByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<ActuarialResponse>> Handle(GetActuarialByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ActuarialResponse> result = new ObjectResponse<ActuarialResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.Actuarial>()
                .Where(d => d.ActuarialId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<ActuarialResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.Actuarial {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail Actuarial {request}", request.Id);
            result.Error("Failed Get Detail Actuarial", ex.Message);
        }
        return result;
    }
}

