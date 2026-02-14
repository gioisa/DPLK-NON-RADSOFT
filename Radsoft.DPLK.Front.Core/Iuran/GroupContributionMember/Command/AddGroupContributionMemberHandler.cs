using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddGroupContributionMemberMapping : Profile
{
    public AddGroupContributionMemberMapping()
    {
        CreateMap<AddGroupContributionMemberRequest, GroupContributionMemberRequest>().ReverseMap();
    }
}

public class AddGroupContributionMemberRequest : GroupContributionMemberRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.GroupContributionMember, AddGroupContributionMemberRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddGroupContributionMemberRequest, Radsoft.DPLK.Front.Data.Model.GroupContributionMember> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class AddGroupContributionMemberHandler : IRequestHandler<AddGroupContributionMemberRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddGroupContributionMemberHandler(
        ILogger<AddGroupContributionMemberHandler> logger,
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

    public async Task<StatusResponse> Handle(AddGroupContributionMemberRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var dataExists = await _Context.Entity<Data.Model.GroupContributionMember>()
                .Include(a => a.GroupParticipantMember)
                .Where(a => a.GroupContributionId == request.GroupContributionId && a.GroupParticipantMemberId == request.GroupParticipantMemberId)
                .Select(a => new
                {
                    a.GroupParticipantMember.Name
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (dataExists is not null)
            {
                result.BadRequest($"Member '{dataExists.Name}' sudah dipilih!");
                return result;
            }

            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.GroupContributionMember>(request);
            data.CreatedBy = request.UserAccountId.ToString();
            data.CreatedAt = DateTime.Now;
            
            var commit = await _Context.AddSave(data);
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
                result.Error("Error while commit at AddGroupContributionMemberHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add GroupContributionMember {request}", request);
            result.Error("Failed Add GroupContributionMember", ex.Message);
        }
        return result;
    }
}

