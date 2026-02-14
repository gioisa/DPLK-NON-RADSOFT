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

public class AddInvestmentTransferRequest : InvestmentTransferRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer, AddInvestmentTransferRequest>, IRequest<ObjectResponse<Guid>>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddInvestmentTransferRequest, Radsoft.DPLK.Front.Data.Model.InvestmentTransfer> map)
    {
        //use this for mapping
        map.ForMember(d => d.CreatedAt, opt => opt.MapFrom(s => DateTime.Now))
            .ForMember(d => d.CreatedBy, opt => opt.MapFrom(s => s.UserAccountId.ToString()))
            .ForMember(d => d.MvGender, opt => opt.MapFrom(s => s.GenderCode))
            .ForMember(d => d.MvReligion, opt => opt.MapFrom(s => s.ReligionCode))
            .ForMember(d => d.MvPlaceOfBirthProvince, opt => opt.MapFrom(s => s.PlaceOfBirthProvinceCode))
            .ForMember(d => d.MvAddressType, opt => opt.MapFrom(s => s.AddressTypeCode))
            .ForMember(d => d.MvProvince, opt => opt.MapFrom(s => s.ProvinceCode))
            .ForMember(d => d.MvMunicipal, opt => opt.MapFrom(s => s.MunicipalCode))
            .ForMember(d => d.MvDistrict, opt => opt.MapFrom(s => s.DistrictCode))
            .ForMember(d => d.MvUrbanVillage, opt => opt.MapFrom(s => s.UrbanVillageCode))
            .ForMember(d => d.FormDate, opt => opt.MapFrom(s => s.FormDate.ToDateOnly()))
            .ForMember(d => d.PaymentDate, opt => opt.MapFrom(s => s.PaymentDate.ToDateOnly()))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => StatusApproval.Draft.ToString()));
    }
}
#endregion

internal class AddInvestmentTransferHandler : IRequestHandler<AddInvestmentTransferRequest, ObjectResponse<Guid>>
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

    public async Task<ObjectResponse<Guid>> Handle(AddInvestmentTransferRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<Guid> result = new();
        try
        {
            #region Document No
            // Generate DocumentNo dengan format: INVTRF + Year + counter (000000000)
            // Format sama seperti caracal admin: INVTRF2024000000001
            const string prefix = "INVTRF";
            const string counterFormat = "000000000";
            var currentYear = DateTime.Now.Year;
            var prefixWithYear = $"{prefix}{currentYear}";
            
            // Query max DocumentNo yang start dengan prefix + year
            var maxDocumentNo = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer>()
                .Where(d => d.DocumentNo != null && d.DocumentNo.StartsWith(prefixWithYear))
                .OrderByDescending(d => d.DocumentNo)
                .Select(d => d.DocumentNo)
                .FirstOrDefaultAsync();
            
            int counter = 1;
            if (!string.IsNullOrEmpty(maxDocumentNo))
            {
                // Extract counter dari DocumentNo (setelah prefix + year)
                var counterString = maxDocumentNo.Substring(prefixWithYear.Length);
                if (int.TryParse(counterString, out int lastCounter))
                {
                    counter = lastCounter + 1;
                }
            }
            
            var documentNo = $"{prefixWithYear}{counter.ToString(counterFormat)}";
            #endregion

            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer>(request);
            data.DocumentNo = documentNo;
            
            if (data.InvestmentTransferId == Guid.Empty)
            {
                data.InvestmentTransferId = Guid.NewGuid();
            }
            
            _Context.Add(data);
            
            if (request.Items != null && request.Items.Count > 0)
            {
                var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem>()
                    .Where(x => x.InvestmentTransferId == data.InvestmentTransferId)
                    .ToListAsync(cancellationToken);

                if (existingItems != null && existingItems.Count > 0)
                {
                    _Context.Delete(existingItems);
                }

                var itemsToAdd = request.Items.Select(itemRequest =>
                {
                    var itemData = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem>(itemRequest);
                    itemData.InvestmentTransferId = data.InvestmentTransferId;
                    itemData.CreatedBy = request.UserAccountId.ToString();
                    itemData.CreatedAt = DateTime.Now;
                    return itemData;
                }).ToList();
                
                _Context.Add(itemsToAdd);
            }

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.Data = data.InvestmentTransferId;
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

