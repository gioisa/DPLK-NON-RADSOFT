using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditGroupContributionMemberMapping : Profile
{
    public EditGroupContributionMemberMapping()
    {
        CreateMap<EditGroupContributionMemberRequest, GroupContributionMemberRequest>().ReverseMap();
    }
}

public class EditGroupContributionMemberRequest : GroupContributionMemberRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.GroupContributionMember, EditGroupContributionMemberRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditGroupContributionMemberRequest, Radsoft.DPLK.Front.Data.Model.GroupContributionMember> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class EditGroupContributionMemberHandler : IRequestHandler<EditGroupContributionMemberRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditGroupContributionMemberHandler(
        ILogger<EditGroupContributionMemberHandler> logger,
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

    public async Task<StatusResponse> Handle(EditGroupContributionMemberRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupContributionMember>()
                .Where(d => d.GroupContributionMemberId == request.Id)
                .FirstOrDefaultAsync();
            if (existingItems != null)
            {
                var item = _Mapper.Map(request, existingItems);
                item.UpdatedBy = request.UserAccountId.ToString();
                item.UpdatedAt = DateTime.Now;

                var commit = await _Context.UpdateSave(item);
                if (commit.Success)
                {
                    await _Mediator.Send(new UpdateAmountGroupContributionRequest
                    {
                        Id = request.GroupContributionId,
                        UserAccountId = request.UserAccountId
                    });
                    _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                    result.OK();
                }
                else
                    result.Error("Error while commit at EditGroupContributionMemberHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id GroupContributionMember {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit GroupContributionMember {request}", request);
            result.Error("Failed Edit GroupContributionMember", ex.Message);
        }
        return result;
    }
}

