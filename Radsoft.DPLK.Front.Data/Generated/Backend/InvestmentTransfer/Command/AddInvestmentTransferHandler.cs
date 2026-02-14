using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddInvestmentTransferMapping : Profile
{
    public AddInvestmentTransferMapping()
    {
        CreateMap<AddInvestmentTransferRequest, InvestmentTransferRequest>().ReverseMap();
    }
}

public class AddInvestmentTransferRequest : InvestmentTransferRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer, AddInvestmentTransferRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddInvestmentTransferRequest, Radsoft.DPLK.Front.Data.Model.InvestmentTransfer> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class AddInvestmentTransferHandler : IRequestHandler<AddInvestmentTransferRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddInvestmentTransferHandler(
        ILogger<AddInvestmentTransferHandler> logger,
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

    public async Task<StatusResponse> Handle(AddInvestmentTransferRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer>(request);
            data.CreatedBy = request.UserAccountId.ToString();
            data.CreatedAt = DateTime.Now;
            
            var commit = await _Context.AddSave(data);
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Error while commit at AddInvestmentTransferHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add InvestmentTransfer {request}", request);
            result.Error("Failed Add InvestmentTransfer", ex.Message);
        }
        return result;
    }
}

