using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetNewsByIdRequest : IRequest<ObjectResponse<NewsResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetNewsByIdHandler : IRequestHandler<GetNewsByIdRequest, ObjectResponse<NewsResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetNewsByIdHandler(
        ILogger<GetNewsByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<NewsResponse>> Handle(GetNewsByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<NewsResponse> result = new ObjectResponse<NewsResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.News>()
                .Where(d => d.NewsId == request.Id)
                .Select(a => new Data.Model.News
                {
                    CreatedAt = a.CreatedAt,
                    CreatedBy = a.CreatedBy,
                    UpdatedAt = a.UpdatedAt,
                    UpdatedBy = a.UpdatedBy,
                    NewsId = a.NewsId,
                    Title = a.Title,
                    Content = a.Content,
                    ExpiredAt = a.ExpiredAt
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<NewsResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.News {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail News {request}", request.Id);
            result.Error("Failed Get Detail News", ex.Message);
        }
        return result;
    }
}

