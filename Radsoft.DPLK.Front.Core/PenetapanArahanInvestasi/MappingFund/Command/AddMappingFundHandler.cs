using Radsoft.DPLK.Front.Data.Model;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddMappingFundMapping : Profile
{
    public AddMappingFundMapping()
    {
        CreateMap<AddMappingFundRequest, MappingFundRequest>().ReverseMap();
    }
}

public class AddMappingFundRequest : MappingFundRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.MappingFund, AddMappingFundRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddMappingFundRequest, Radsoft.DPLK.Front.Data.Model.MappingFund> map)
    {
        //use this for mapping
        map.ForMember(d => d.CreatedAt, opt => opt.MapFrom(s => DateTime.Now))
            .ForMember(d => d.CreatedBy, opt => opt.MapFrom(s => s.UserAccountId.ToString()))
            .ForMember(d => d.EffectiveDate, opt => opt.MapFrom(s => s.EffectiveDate.ToDateOnly()))
            .ForMember(d => d.MvRiskAppetite, opt => opt.MapFrom(s => s.RiskAppetiteCode));
    }
}
#endregion

internal class AddMappingFundHandler : IRequestHandler<AddMappingFundRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddMappingFundHandler(
        ILogger<AddMappingFundHandler> logger,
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

    public async Task<StatusResponse> Handle(AddMappingFundRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.MappingFund>(request);
            data.MappingFundId = Guid.NewGuid();

            
            var items = new List<Radsoft.DPLK.Front.Data.Model.MappingFundItem>();
            if (request.Items.Count > 0)
            {
                foreach (var item in request.Items)
                {

                    var mappingFundObject = new Radsoft.DPLK.Front.Data.Model.MappingFundItem();
                    mappingFundObject.MappingFundItemId = Guid.NewGuid();
                    mappingFundObject.MappingFundId = data.MappingFundId;
                    mappingFundObject.CreatedAt = DateTime.Now;
                    mappingFundObject.CreatedBy = request.UserAccountId.ToString();
                    mappingFundObject.CoreFundId = item.CoreFundId;
                    mappingFundObject.Persentase = item.Persentase;
                    items.Add(mappingFundObject);
                }
            }

            var approvalStatus = request.IsPIC ? StatusApproval.Approved.ToString() : StatusApproval.Pending.ToString();

            if (request.ParticipantType == ParticipantType.Group && request.Members != null && request.Members.Count > 0)
            {

                var mappingFundMembers = new List<Radsoft.DPLK.Front.Data.Model.MappingFundMember>();
                var mappingFundMemberItes = new List<Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem>();
                foreach (var member in request.Members)
                {
                    var mappingFundMemberObject = new Radsoft.DPLK.Front.Data.Model.MappingFundMember();
                    mappingFundMemberObject.MappingFundMemberId = Guid.NewGuid();
                    mappingFundMemberObject.MappingFundId = data.MappingFundId;
                    mappingFundMemberObject.CoreGroupParticipantMemberId = member.CoreGroupParticipantMemberId;
                    mappingFundMemberObject.EffectiveDate = member.EffectiveDate.HasValue ? DateOnly.FromDateTime(member.EffectiveDate.Value) : null;
                    mappingFundMemberObject.CreatedAt = DateTime.Now;
                    mappingFundMemberObject.CreatedBy = request.UserAccountId.ToString();
                    mappingFundMemberObject.Status = approvalStatus;
                    mappingFundMembers.Add(mappingFundMemberObject);

                    if (member.Items == null && member.Items.Count <= 0)
                    {
                        result.BadRequest("Terdapat member yang tidak memiliki Fund, harap tambahkan fund pada member tersebut.");
                        return result;
                    }

                    foreach (var itemMember in member.Items)
                    {
                        var mappingFundMemberItemObject = new Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem();
                        mappingFundMemberItemObject.MappingFundMemberItemId = Guid.NewGuid();
                        mappingFundMemberItemObject.MappingFundMemberId = mappingFundMemberObject.MappingFundMemberId;
                        mappingFundMemberItemObject.CoreFundId = itemMember.CoreFundId;
                        mappingFundMemberItemObject.Persentase = itemMember.Persentase;
                        mappingFundMemberItemObject.CreatedAt = DateTime.Now;
                        mappingFundMemberItemObject.CreatedBy = request.UserAccountId.ToString();
                        mappingFundMemberItes.Add(mappingFundMemberItemObject);
                    }
                }
                _Context.Add(mappingFundMembers);
                _Context.Add(mappingFundMemberItes);
            }

            _Context.Add(data);
            _Context.Add(items);

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Error while commit at AddMappingFundHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add MappingFund {request}", request);
            result.Error("Failed Add MappingFund", ex.Message);
        }
        return result;
    }
}

