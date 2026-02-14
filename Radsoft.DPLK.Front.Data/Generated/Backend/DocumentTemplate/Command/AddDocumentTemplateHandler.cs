using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddDocumentTemplateMapping : Profile
{
    public AddDocumentTemplateMapping()
    {
        CreateMap<AddDocumentTemplateRequest, DocumentTemplateRequest>().ReverseMap();
    }
}

public class AddDocumentTemplateRequest : DocumentTemplateRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.DocumentTemplate, AddDocumentTemplateRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddDocumentTemplateRequest, Radsoft.DPLK.Front.Data.Model.DocumentTemplate> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class AddDocumentTemplateHandler : IRequestHandler<AddDocumentTemplateRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddDocumentTemplateHandler(
        ILogger<AddDocumentTemplateHandler> logger,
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

    public async Task<StatusResponse> Handle(AddDocumentTemplateRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.DocumentTemplate>(request);
            data.CreatedBy = request.UserAccountId.ToString();
            data.CreatedAt = DateTime.Now;
            
            var commit = await _Context.AddSave(data);
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Error while commit at AddDocumentTemplateHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add DocumentTemplate {request}", request);
            result.Error("Failed Add DocumentTemplate", ex.Message);
        }
        return result;
    }
}

