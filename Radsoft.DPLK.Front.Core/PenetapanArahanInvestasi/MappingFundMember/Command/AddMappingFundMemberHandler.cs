using Radsoft.DPLK.Front.Data.Model;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddMappingFundMemberMapping : Profile
{
    public AddMappingFundMemberMapping()
    {
        CreateMap<AddMappingFundMemberRequest, MappingFundMemberRequest>().ReverseMap();
    }
}

public class AddMappingFundMemberRequest : MappingFundMemberRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.MappingFundMember, AddMappingFundMemberRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddMappingFundMemberRequest, Radsoft.DPLK.Front.Data.Model.MappingFundMember> map)
    {
        //use this for mapping
        map.ForMember(d => d.CreatedAt, opt => opt.MapFrom(s => DateTime.Now))
            .ForMember(d => d.CreatedBy, opt => opt.MapFrom(s => s.UserAccountId.ToString()))
            .ForMember(d => d.EffectiveDate, opt => opt.MapFrom(s => s.EffectiveDate.ToDateOnly()));
    }
}
#endregion

internal class AddMappingFundMemberHandler : IRequestHandler<AddMappingFundMemberRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddMappingFundMemberHandler(
        ILogger<AddMappingFundMemberHandler> logger,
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

    public async Task<StatusResponse> Handle(AddMappingFundMemberRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {

            var dataExists = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.MappingFundMember>()
                .Where(f => f.CoreGroupParticipantMemberId == request.CoreGroupParticipantMemberId).ToListAsync();

            // Delete existing data
            if (dataExists != null && dataExists.Count > 0)
            {
                var existingMemberIds = dataExists.Select(m => m.MappingFundMemberId).ToList();
                
                var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem>()
                    .Where(item => existingMemberIds.Contains(item.MappingFundMemberId))
                    .ToListAsync();

                if (existingItems != null && existingItems.Count > 0)
                {
                    _Context.Delete(existingItems);
                }

                _Context.Delete(dataExists);
            }

            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.MappingFundMember>(request);
            data.MappingFundMemberId = Guid.NewGuid();
            data.Status = StatusApproval.Pending.ToString();

            var mappingFundMemberItes = new List<Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem>();
            if (request.Items.Count > 0)
            {
                foreach (var itemMember in request.Items)
                {
                    var mappingFundMemberItemObject = new Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem();
                    mappingFundMemberItemObject.MappingFundMemberItemId = Guid.NewGuid();
                    mappingFundMemberItemObject.MappingFundMemberId = data.MappingFundMemberId;
                    mappingFundMemberItemObject.CoreFundId = itemMember.CoreFundId;
                    mappingFundMemberItemObject.Persentase = itemMember.Persentase;
                    mappingFundMemberItemObject.CreatedAt = DateTime.Now;
                    mappingFundMemberItemObject.CreatedBy = request.UserAccountId.ToString();
                    mappingFundMemberItes.Add(mappingFundMemberItemObject);
                }
            }

            _Context.Add(data);
            if (mappingFundMemberItes.Count > 0)
            {
                _Context.Add(mappingFundMemberItes);
            }

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Error while commit at AddMappingFundMemberHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add MappingFundMember {request}", request);
            result.Error("Failed Add MappingFundMember", ex.Message);
        }
        return result;
    }
}

