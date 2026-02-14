using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditInvestmentTransferMapping : Profile
{
    public EditInvestmentTransferMapping()
    {
        CreateMap<EditInvestmentTransferRequest, InvestmentTransferRequest>().ReverseMap();
    }
}

public class EditInvestmentTransferRequest : InvestmentTransferRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer, EditInvestmentTransferRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditInvestmentTransferRequest, Radsoft.DPLK.Front.Data.Model.InvestmentTransfer> map)
    {
        //use this for mapping
        map.ForMember(d => d.UpdatedAt, opt => opt.MapFrom(s => DateTime.Now))
            .ForMember(d => d.UpdatedBy, opt => opt.MapFrom(s => s.UserAccountId.ToString()))
            .ForMember(d => d.MvGender, opt => opt.MapFrom(s => s.GenderCode))
            .ForMember(d => d.MvReligion, opt => opt.MapFrom(s => s.ReligionCode))
            .ForMember(d => d.MvPlaceOfBirthProvince, opt => opt.MapFrom(s => s.PlaceOfBirthProvinceCode))
            .ForMember(d => d.MvAddressType, opt => opt.MapFrom(s => s.AddressTypeCode))
            .ForMember(d => d.MvProvince, opt => opt.MapFrom(s => s.ProvinceCode))
            .ForMember(d => d.MvMunicipal, opt => opt.MapFrom(s => s.MunicipalCode))
            .ForMember(d => d.MvDistrict, opt => opt.MapFrom(s => s.DistrictCode))
            .ForMember(d => d.MvUrbanVillage, opt => opt.MapFrom(s => s.UrbanVillageCode))
            .ForMember(d => d.FormDate, opt => opt.MapFrom(s => s.FormDate.ToDateOnly()))
            .ForMember(d => d.PaymentDate, opt => opt.MapFrom(s => s.PaymentDate.ToDateOnly()));
    }
}
#endregion

internal class EditInvestmentTransferHandler : IRequestHandler<EditInvestmentTransferRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditInvestmentTransferHandler(
        ILogger<EditInvestmentTransferHandler> logger,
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

    public async Task<StatusResponse> Handle(EditInvestmentTransferRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer>()
                .Where(d => d.InvestmentTransferId == request.Id)
                .FirstOrDefaultAsync();
            if (existingItems != null)
            {
                var item = _Mapper.Map(request, existingItems);
                
                // Update InvestmentTransfer ke ChangeTracker (belum commit)
                _Context.Update(item);
                
                // Handle Items (delete-insert pattern) - semua dalam satu transaksi
                if (request.Items != null)
                {
                    // Delete existing items
                    var existingItemList = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem>()
                        .Where(x => x.InvestmentTransferId == request.Id)
                        .ToListAsync(cancellationToken);

                    if (existingItemList != null && existingItemList.Count > 0)
                    {
                        _Context.Delete(existingItemList);
                    }

                    // Insert new items - add ke ChangeTracker (belum commit)
                    if (request.Items.Count > 0)
                    {
                        var itemsToAdd = request.Items.Select(itemRequest =>
                        {
                            var itemData = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem>(itemRequest);
                            itemData.InvestmentTransferId = request.Id;
                            itemData.CreatedBy = request.UserAccountId.ToString();
                            itemData.CreatedAt = DateTime.Now;
                            return itemData;
                        }).ToList();
                        
                        _Context.Add(itemsToAdd);
                    }
                }

                // Commit semua sekaligus (InvestmentTransfer + Items) dalam satu transaksi
                var commit = await _Context.Commit();
                if (commit.Success)
                {
                    _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                    result.OK();
                }
                else
                    result.Error("Error while commit at EditInvestmentTransferHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id InvestmentTransfer {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit InvestmentTransfer {request}", request);
            result.Error("Failed Edit InvestmentTransfer", ex.Message);
        }
        return result;
    }
}

