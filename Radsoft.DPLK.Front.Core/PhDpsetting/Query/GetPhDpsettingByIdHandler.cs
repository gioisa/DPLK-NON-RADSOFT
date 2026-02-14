using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetPhDpsettingByIdRequest : IRequest<ObjectResponse<PhDpsettingResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetPhDpsettingByIdHandler : IRequestHandler<GetPhDpsettingByIdRequest, ObjectResponse<PhDpsettingResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetPhDpsettingByIdHandler(
        ILogger<GetPhDpsettingByIdHandler> logger,
        IMapper mapper,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<ObjectResponse<PhDpsettingResponse>> Handle(GetPhDpsettingByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<PhDpsettingResponse> result = new ObjectResponse<PhDpsettingResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.PhDpsetting>()
                .Where(d => d.PhDpsettingId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                var mvGrade = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Grade));
                var mvPosition = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Position));

                result.Data = _Mapper.Map<PhDpsettingResponse>(item);
                result.Data.Grade = mvGrade.ToReference(item.MvGrade);
                result.Data.Position = mvPosition.ToReference(item.MvPosition);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.PhDpsetting {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail PhDpsetting {request}", request.Id);
            result.Error("Failed Get Detail PhDpsetting", ex.Message);
        }
        return result;
    }
}

