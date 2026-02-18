using Radsoft.DPLK.Front.Data.Model;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetBenefitPaymentBeneficiaryByIdRequest : IRequest<ObjectResponse<BenefitPaymentBeneficiaryResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetBenefitPaymentBeneficiaryByIdHandler : IRequestHandler<GetBenefitPaymentBeneficiaryByIdRequest, ObjectResponse<BenefitPaymentBeneficiaryResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetBenefitPaymentBeneficiaryByIdHandler(
        ILogger<GetBenefitPaymentBeneficiaryByIdHandler> logger,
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

    public async Task<ObjectResponse<BenefitPaymentBeneficiaryResponse>> Handle(GetBenefitPaymentBeneficiaryByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<BenefitPaymentBeneficiaryResponse> result = new ObjectResponse<BenefitPaymentBeneficiaryResponse>();
        try
        {
            //var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary>()
            //    .Where(d => d.BenefitPaymentBeneficiaryId == request.Id)
            //    .AsNoTracking()
            //    .FirstOrDefaultAsync();
            //if (item != null)
            //{
            //    var mvBeneficiaryRelation = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.BeneficiaryRelation));

            //    result.Data = _Mapper.Map<BenefitPaymentBeneficiaryResponse>(item);
            //    result.Data.BeneficiaryRelation = mvBeneficiaryRelation.ToReference(item.MvBeneficiaryRelation);
            //    result.OK();
            //}
            //else
            //    result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary {request.Id} Tidak Ditemukan");

            var item = await _Context.Entity<BenefitPaymentBeneficiary>().Where(d => d.BenefitPaymentId == request.Id)
                                        .Join(_Context.Entity<BenefitPayment>().AsNoTracking(),
                                             bpb => bpb.BenefitPaymentId,
                                             bp => bp.BenefitPaymentId,
                                             (bpb, bp) => new { bpb, bp })
                                        .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<BenefitPaymentBeneficiaryResponse>(item.bpb);

                var mvBeneficiaryRelation = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.BeneficiaryRelation));
                var ptkpStatus = _Context.Entity<PtkpstatusSetting>().AsNoTracking()
                                        .Where(d => d.CorePtkpstatusSettingId == item.bpb.PtkpstatusId)
                                        .FirstOrDefault();

                var AnnuitasCompany = _Context.Entity<InsuranceCompanies>().AsNoTracking()
                                        .Where(d => d.CoreInsuranceCompanyId == item.bpb.AnnuityCompany)
                                        .Join(_Context.Entity<Bank>().AsNoTracking(),
                                            an => an.CoreBankId,
                                            bk => bk.CoreBankId,
                                        (an, bk) => new { an = an, bk = bk })
                                        .FirstOrDefault();

                result.Data.PtkpstatusId = ptkpStatus != null ? ptkpStatus.CorePtkpstatusSettingId : null;
                result.Data.BeneficiaryRelation = mvBeneficiaryRelation.ToReference(item.bpb.MvBeneficiaryRelation);
                //result.Data.ProductId = item.bp.ProductId;
                //result.Data.ProductName = item.bp.Product.Name;
                if (AnnuitasCompany != null) {
                    result.Data.InsuranceCompany = new InsuranceCompaniesResponse
                    {
                        Id = AnnuitasCompany.an.InsuranceCompanyId,
                        CoreInsuranceCompanyId = AnnuitasCompany.an.CoreInsuranceCompanyId,
                        CompanyName = AnnuitasCompany?.an.CompanyName ?? string.Empty,
                        BankName = AnnuitasCompany?.bk.Name ?? string.Empty,
                        BankBranch = AnnuitasCompany?.an.BankBranch ?? string.Empty,
                        AccountHolderName = AnnuitasCompany?.an.AccountHolderName ?? string.Empty,
                        AccountNumber = AnnuitasCompany?.an.AccountNumber ?? string.Empty,
                    };
                }

                if (item.bpb.ParticipantType == ParticipantType.Individu.ToString())
                {
                    var getBenficary = _Context.Entity<ParticipantBeneficiary>().AsNoTracking()
                                               .Where(p => p.CoreParticipantBeneficiaryId == item.bpb.CoreParticipantBeneficiaryId)
                                               .FirstOrDefault();

                    result.Data.CoreParticipantBeneficiaryId = getBenficary?.CoreParticipantBeneficiaryId;
                }
                else
                {
                    if (item.bpb.ParticipantType == ParticipantType.Individu.ToString())
                    {
                        var getBenficary = _Context.Entity<GroupParticipantMemberBeneficiary>().AsNoTracking()
                                                   .Where(p => p.CoreGroupParticipantMemberBeneficiaryId == item.bpb.CoreParticipantBeneficiaryId)
                                                   .FirstOrDefault();

                        result.Data.CoreParticipantBeneficiaryId = getBenficary?.CoreGroupParticipantMemberBeneficiaryId;

                        //result.Data.BeneficiaryName = getBenficary?.Name ?? string.Empty;
                    }
                }
            }

            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail BenefitPaymentBeneficiary {request}", request.Id);
            result.Error("Failed Get Detail BenefitPaymentBeneficiary", ex.Message);
        }
        return result;
    }
}

