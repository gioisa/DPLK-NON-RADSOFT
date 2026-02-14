using HeyRed.Mime;

namespace Radsoft.DPLK.Front.Core.Command;

internal class UploadRepositoryHandler : IRequestHandler<UploadRepositoryRequest, ObjectResponse<Guid>>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UploadRepositoryHandler(
        ILogger<UploadRepositoryHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<ObjectResponse<Guid>> Handle(UploadRepositoryRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<Guid> result = new();
        try
        {
            if (request.File is null && request.FileByte is null)
            {
                result.BadRequest("File belum terlampir!");
                return result;
            }

            var dataRepository = await _Context.Entity<Data.Model.Repository>()
                    .Where(d => d.Modul == request.Modul && d.Code == request.Code)
                    .FirstOrDefaultAsync();

            var id = request.RepositoryId ?? Guid.NewGuid();
            string filename = request.File?.Filename;
            string file = request.File?.Base64;

            if (request.FileByte is not null)
            {
                filename = request.FileByte.Filename;
                file = Convert.ToBase64String(request.FileByte.File);
            }

            if (request.Replace && dataRepository is not null)
                _Context.Delete(dataRepository);

            _Context.Add(new Data.Model.Repository
            {
                CreatedAt = DateTime.Now,
                CreatedBy = request.UserAccountId.ToString(),
                RepositoryId = id,
                Code = request.Code,
                ModulId = request.ModulId,
                Modul = request.Modul,
                Description = request.Description,
                FileName = filename,
                Extension = Path.GetExtension(filename),
                MimeType = MimeTypesMap.GetMimeType(Path.GetExtension(filename)),
                Base64 = file,
            });

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.Data = id;
                result.OK();
            }
            else
                result.BadRequest(commit.Message);
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Upload Repository");
            result.Error("Failed Upload Repository", ex.Message);
        }
        return result;
    }
}
