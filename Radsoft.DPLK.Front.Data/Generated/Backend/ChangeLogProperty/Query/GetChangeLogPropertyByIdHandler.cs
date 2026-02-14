using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetChangeLogPropertyByIdRequest : IRequest<ObjectResponse<ChangeLogPropertyResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetChangeLogPropertyByIdHandler : IRequestHandler<GetChangeLogPropertyByIdRequest, ObjectResponse<ChangeLogPropertyResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetChangeLogPropertyByIdHandler(
        ILogger<GetChangeLogPropertyByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<ChangeLogPropertyResponse>> Handle(GetChangeLogPropertyByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ChangeLogPropertyResponse> result = new ObjectResponse<ChangeLogPropertyResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ChangeLogProperty>()
                .Where(d => d.ChangeLogPropertyId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<ChangeLogPropertyResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.ChangeLogProperty {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail ChangeLogProperty {request}", request.Id);
            result.Error("Failed Get Detail ChangeLogProperty", ex.Message);
        }
        return result;
    }
}

