namespace Radsoft.DPLK.Front.Core.Command;

internal class UpdateRepositoryHandler : IRequestHandler<UpdateRepositoryRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly ICompressHelper _CompressHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UpdateRepositoryHandler(
        ILogger<UpdateRepositoryHandler> logger,
        IMediator mediator,
        ICompressHelper compressHelper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _CompressHelper = compressHelper;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(UpdateRepositoryRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var sync = await _Mediator.Send(new GetSyncRepositoryRequest
            {
                Moduls = request.Moduls,
                ParticipantId = request.CoreParticipantId,
                ParticipantType = request.ParticipantType,
                IsPic = request.IsPic
            });

            if (!sync.Succeeded)
            {
                result.BadRequest(sync.GetErrorMessage());
                return result;
            }

            var deleteIds = sync.List
                .Where(a => a.IsDeleted)
                .Select(a => a.RepositoryId)
                .ToList();

            var addIds = sync.List
                .Where(a => !a.IsDeleted)
                .Select(a => a.RepositoryId)
                .ToList();

            var checkExistingIds = await _Context.Entity<Data.Model.Repository>()
                    .Where(a => addIds.Contains(a.RepositoryId))
                    .AsNoTracking()
                    .Select(a => a.RepositoryId)
                    .ToListAsync();

            if (checkExistingIds.Count > 0)
                deleteIds.AddRange(checkExistingIds);

            if (deleteIds.Count > 0)
                await _Context.Entity<Data.Model.Repository>()
                    .Where(a => deleteIds.Contains(a.RepositoryId))
                    .ExecuteDeleteAsync();

            var adds = sync.List
                .Where(a => !a.IsDeleted)
                .Select(a => new Data.Model.Repository
                {
                    CreatedAt = DateTime.Now,
                    CreatedBy = request.UserAccountId.ToString(),
                    RepositoryId = a.RepositoryId,
                    Code = request.ParticipantId.ToString(),
                    Modul = a.Modul,
                    FileName = a.FileName,
                    Description = a.Description,
                    Extension = a.Extension,
                    Base64 = _CompressHelper.DecompressToString(a.Base64Compressed),
                    MimeType = a.MimeType
                })
                .ToList();

            if (adds.Count > 0)
            {
                _Context.Add(adds);

                var commit = await _Context.Commit();
                if (!commit.Success)
                {
                    _Logger.LogError(commit.ex, "Something went wrong while commit at Update Repository");
                    result.Error("Something went wrong while commit at Update Repository", commit.Message);
                    return result;
                }
            }

            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, $"Failed Update Repository {request.ParticipantType}");
            result.Error($"Failed Update Repository {request.ParticipantType}", ex.Message);
        }
        return result;
    }
}
