using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditGroupContributionPaymentCodeMapping : Profile
{
    public EditGroupContributionPaymentCodeMapping()
    {
        CreateMap<EditGroupContributionPaymentCodeRequest, GroupContributionPaymentCodeRequest>().ReverseMap();
    }
}

public class EditGroupContributionPaymentCodeRequest : GroupContributionPaymentCodeRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.GroupContributionPaymentCode, EditGroupContributionPaymentCodeRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditGroupContributionPaymentCodeRequest, Radsoft.DPLK.Front.Data.Model.GroupContributionPaymentCode> map)
    {
        //use this for mapping
        map.ForMember(d => d.UpdatedAt, opt => opt.MapFrom(s => DateTime.Now))
            .ForMember(d => d.UpdatedBy, opt => opt.MapFrom(s => s.UserAccountId.ToString()))
            .ForMember(d => d.StartDate, opt => opt.MapFrom(s => s.StartDate.ToDateOnly()))
            .ForMember(d => d.EndDate, opt => opt.MapFrom(s => s.EndDate.ToDateOnly()));
    }
}
#endregion

internal class EditGroupContributionPaymentCodeHandler : IRequestHandler<EditGroupContributionPaymentCodeRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditGroupContributionPaymentCodeHandler(
        ILogger<EditGroupContributionPaymentCodeHandler> logger,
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

    public async Task<StatusResponse> Handle(EditGroupContributionPaymentCodeRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupContributionPaymentCode>()
                .Where(d => d.GroupContributionPaymentCodeId == request.Id)
                .FirstOrDefaultAsync();
            if (existingItems != null)
            {
                var item = _Mapper.Map(request, existingItems);

                item.Status = request.IsDraft ? StatusApproval.Draft.ToString() : StatusApproval.Active.ToString();

                var commit = await _Context.UpdateSave(item);
                if (commit.Success)
                {
                    _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                    result.OK();
                }
                else
                    result.Error("Error while commit at EditGroupContributionPaymentCodeHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id GroupContributionPaymentCode {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit GroupContributionPaymentCode {request}", request);
            result.Error("Failed Edit GroupContributionPaymentCode", ex.Message);
        }
        return result;
    }
}

