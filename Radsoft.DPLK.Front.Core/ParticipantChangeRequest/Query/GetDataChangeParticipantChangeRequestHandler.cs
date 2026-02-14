using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetDataChangeParticipantChangeRequestRequest : IRequest<ObjectResponse<string>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetDataChangeParticipantChangeRequestHandler : IRequestHandler<GetDataChangeParticipantChangeRequestRequest, ObjectResponse<string>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly ICompressHelper _CompressHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetDataChangeParticipantChangeRequestHandler(
        ILogger<GetDataChangeParticipantChangeRequestHandler> logger,
        IMapper mapper,
        ICompressHelper compressHelper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _CompressHelper = compressHelper;
        _Context = context;
    }

    public async Task<ObjectResponse<string>> Handle(GetDataChangeParticipantChangeRequestRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<string> result = new();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantChangeRequest>()
                .Where(d => d.ParticipantChangeRequestId == request.Id)
                .AsNoTracking()
                .Select(a => a.DataChange)
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _CompressHelper.DecompressToString(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.ParticipantChangeRequest {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Data Change ParticipantChangeRequest {request}", request.Id);
            result.Error("Failed Get Data Change ParticipantChangeRequest", ex.Message);
        }
        return result;
    }
}

