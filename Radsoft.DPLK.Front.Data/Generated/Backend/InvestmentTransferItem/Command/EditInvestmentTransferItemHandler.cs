using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditInvestmentTransferItemMapping : Profile
{
    public EditInvestmentTransferItemMapping()
    {
        CreateMap<EditInvestmentTransferItemRequest, InvestmentTransferItemRequest>().ReverseMap();
    }
}

public class EditInvestmentTransferItemRequest : InvestmentTransferItemRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem, EditInvestmentTransferItemRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditInvestmentTransferItemRequest, Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class EditInvestmentTransferItemHandler : IRequestHandler<EditInvestmentTransferItemRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditInvestmentTransferItemHandler(
        ILogger<EditInvestmentTransferItemHandler> logger,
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

    public async Task<StatusResponse> Handle(EditInvestmentTransferItemRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem>()
                .Where(d => d.InvestmentTransferItemId == request.Id)
                .FirstOrDefaultAsync();
            if (existingItems != null)
            {
                var item = _Mapper.Map(request, existingItems);
                item.UpdatedBy = request.UserAccountId.ToString();
                item.UpdatedAt = DateTime.Now;

                var commit = await _Context.UpdateSave(item);
                if (commit.Success)
                {
                    _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                    result.OK();
                }
                else
                    result.Error("Error while commit at EditInvestmentTransferItemHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id InvestmentTransferItem {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit InvestmentTransferItem {request}", request);
            result.Error("Failed Edit InvestmentTransferItem", ex.Message);
        }
        return result;
    }
}

