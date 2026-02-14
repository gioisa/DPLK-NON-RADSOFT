using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetRepositoryByIdRequest : IRequest<ObjectResponse<RepositoryResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetRepositoryByIdHandler : IRequestHandler<GetRepositoryByIdRequest, ObjectResponse<RepositoryResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetRepositoryByIdHandler(
        ILogger<GetRepositoryByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<RepositoryResponse>> Handle(GetRepositoryByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<RepositoryResponse> result = new ObjectResponse<RepositoryResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.Repository>()
                .Where(d => d.RepositoryId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<RepositoryResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.Repository {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail Repository {request}", request.Id);
            result.Error("Failed Get Detail Repository", ex.Message);
        }
        return result;
    }
}

