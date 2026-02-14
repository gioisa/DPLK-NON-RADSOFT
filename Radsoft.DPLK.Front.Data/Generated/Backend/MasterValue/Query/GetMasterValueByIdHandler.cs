using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetMasterValueByIdRequest : IRequest<ObjectResponse<MasterValueResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetMasterValueByIdHandler : IRequestHandler<GetMasterValueByIdRequest, ObjectResponse<MasterValueResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetMasterValueByIdHandler(
        ILogger<GetMasterValueByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<MasterValueResponse>> Handle(GetMasterValueByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<MasterValueResponse> result = new ObjectResponse<MasterValueResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.MasterValue>()
                .Where(d => d.MasterValueId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<MasterValueResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.MasterValue {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail MasterValue {request}", request.Id);
            result.Error("Failed Get Detail MasterValue", ex.Message);
        }
        return result;
    }
}

