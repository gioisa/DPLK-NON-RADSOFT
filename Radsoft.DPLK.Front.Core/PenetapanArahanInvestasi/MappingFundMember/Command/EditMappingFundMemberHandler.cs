using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditMappingFundMemberMapping : Profile
{
    public EditMappingFundMemberMapping()
    {
        CreateMap<EditMappingFundMemberRequest, MappingFundMemberRequest>().ReverseMap();
    }
}

public class EditMappingFundMemberRequest : MappingFundMemberRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.MappingFundMember, EditMappingFundMemberRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditMappingFundMemberRequest, Radsoft.DPLK.Front.Data.Model.MappingFundMember> map)
    {
        //use this for mapping
        map.ForMember(d => d.UpdatedAt, opt => opt.MapFrom(s => DateTime.Now))
            .ForMember(d => d.UpdatedBy, opt => opt.MapFrom(s => s.UserAccountId.ToString()))
            .ForMember(d => d.EffectiveDate, opt => opt.MapFrom(s => s.EffectiveDate.ToDateOnly()));
    }
}
#endregion

internal class EditMappingFundMemberHandler : IRequestHandler<EditMappingFundMemberRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditMappingFundMemberHandler(
        ILogger<EditMappingFundMemberHandler> logger,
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

    public async Task<StatusResponse> Handle(EditMappingFundMemberRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.MappingFundMember>()
                .Where(d => d.MappingFundMemberId == request.Id)
                .FirstOrDefaultAsync();
            if (existingItems != null)
            {
                var item = _Mapper.Map(request, existingItems);
                
                var commit = await _Context.UpdateSave(item);
                if (commit.Success)
                {
                    _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                    result.OK();
                }
                else
                    result.Error("Error while commit at EditMappingFundMemberHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id MappingFundMember {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit MappingFundMember {request}", request);
            result.Error("Failed Edit MappingFundMember", ex.Message);
        }
        return result;
    }
}

