using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class BatchSaveInvestmentTransferItemMapping : Profile
{
    public BatchSaveInvestmentTransferItemMapping()
    {
        CreateMap<InvestmentTransferItemRequest, Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem>();
    }
}

public class BatchSaveInvestmentTransferItemRequest : IRequest<StatusResponse>
{
    [Required]
    public Guid InvestmentTransferId { get; set; }
    [Required]
    public List<InvestmentTransferItemRequest> Items { get; set; } = new();
    [Required]
    public Guid UserAccountId { get; set; }
}
#endregion

internal class BatchSaveInvestmentTransferItemHandler : IRequestHandler<BatchSaveInvestmentTransferItemRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public BatchSaveInvestmentTransferItemHandler(
        ILogger<BatchSaveInvestmentTransferItemHandler> logger,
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

    public async Task<StatusResponse> Handle(BatchSaveInvestmentTransferItemRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem>()
                .Where(x => x.InvestmentTransferId == request.InvestmentTransferId)
                .ToListAsync();

            if (existingItems != null && existingItems.Count > 0)
            {
                foreach (var item in existingItems)
                {
                    var deleteResult = await _Context.DeleteSave(item);
                    if (!deleteResult.Success)
                    {
                        _Logger.LogError("Failed to delete existing item {ItemId}: {Message}", item.InvestmentTransferItemId, deleteResult.Message);
                        result.Error("Failed to delete existing items", deleteResult.Message);
                        return result;
                    }
                }
            }

            if (request.Items != null && request.Items.Count > 0)
            {
                foreach (var itemRequest in request.Items)
                {
                    var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem>(itemRequest);
                    data.InvestmentTransferId = request.InvestmentTransferId;
                    data.CreatedBy = request.UserAccountId.ToString();
                    data.CreatedAt = DateTime.Now;

                    var commit = await _Context.AddSave(data);
                    if (!commit.Success)
                    {
                        _Logger.LogError("Failed to add item: {Message}", commit.Message);
                        result.Error("Failed to add items", commit.Message);
                        return result;
                    }
                }
            }

            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed BatchSave InvestmentTransferItem {request}", request);
            result.Error("Failed BatchSave InvestmentTransferItem", ex.Message);
        }
        return result;
    }
}

