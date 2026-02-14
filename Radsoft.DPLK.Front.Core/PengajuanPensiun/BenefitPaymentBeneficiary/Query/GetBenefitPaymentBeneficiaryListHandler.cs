using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetBenefitPaymentBeneficiaryListRequest : ListRequest,IListRequest<GetBenefitPaymentBeneficiaryListRequest>,IRequest<ListResponse<BenefitPaymentBeneficiaryResponse>>
{
}

internal class GetBenefitPaymentBeneficiaryListHandler : IRequestHandler<GetBenefitPaymentBeneficiaryListRequest, ListResponse<BenefitPaymentBeneficiaryResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetBenefitPaymentBeneficiaryListHandler(
        ILogger<GetBenefitPaymentBeneficiaryListHandler> logger,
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

    public async Task<ListResponse<BenefitPaymentBeneficiaryResponse>> Handle(GetBenefitPaymentBeneficiaryListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<BenefitPaymentBeneficiaryResponse> result = new ListResponse<BenefitPaymentBeneficiaryResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary, bool>>> where = [];
			
            if (request.Filter != null && request.Filter.Count > 0)
			{
				foreach (var f in request.Filter)
				{
					var obj = ListExpression(f.Search, f.Field, true);
					if (obj.where != null)
						where.Add(obj.where);
				}
			}
            
			if (where != null && where.Count > 0)
			{
				foreach (var w in where)
				{
					query = query.Where(w);
				}
			}
            
			if (request.Sort != null)
            {
				column_sort = ListExpression(request.Sort.Field, request.Sort.Field, false).order!;
				if(column_sort != null)
					query = request.Sort.Type == SortTypeEnum.ASC ? query.OrderBy(column_sort) : query.OrderByDescending(column_sort);
				else
					query = query.OrderBy(d=>d.BenefitPaymentBeneficiaryId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = [];

            if (data_list is not null && data_list.Count > 0)
            {
                var mvBeneficiaryRelation = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.BeneficiaryRelation));

                foreach (var item in data_list)
                {
                    var obj = _Mapper.Map<BenefitPaymentBeneficiaryResponse>(item);
                    obj.BeneficiaryRelation = mvBeneficiaryRelation.ToReference(item.MvBeneficiaryRelation);
                    result.List.Add(obj);
                }
            }

			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List BenefitPaymentBeneficiary {request}", request);
            result.Error("Failed Get List BenefitPaymentBeneficiary", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "benefitpaymentbeneficiaryid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _BenefitPaymentBeneficiaryId))
							result_where = (d => d.BenefitPaymentBeneficiaryId == _BenefitPaymentBeneficiaryId);
						else
							result_where = (d => d.BenefitPaymentBeneficiaryId == Guid.Empty);
					}
					else
						result_order = (d => d.BenefitPaymentBeneficiaryId);
					break;

				case "addressline":
					if(is_where)
					{
						result_where = (d => d.AddressLine.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AddressLine);
					break;

				case "annuitycompany":
					if(is_where)
					{
						if (long.TryParse(search, out var _AnnuityCompany))
							result_where = (d => d.AnnuityCompany == _AnnuityCompany);
					}
					else
						result_order = (d => d.AnnuityCompany);
					break;

				case "bankaccountname":
					if(is_where)
					{
						result_where = (d => d.BankAccountName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.BankAccountName);
					break;

				case "bankaccountnumber":
					if(is_where)
					{
						result_where = (d => d.BankAccountNumber.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.BankAccountNumber);
					break;

				case "bankbranchname":
					if(is_where)
					{
						result_where = (d => d.BankBranchName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.BankBranchName);
					break;

				case "bankname":
					if(is_where)
					{
						result_where = (d => d.BankName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.BankName);
					break;

				case "benefitpaymentid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _BenefitPaymentId))
							result_where = (d => d.BenefitPaymentId == _BenefitPaymentId);
						else
							result_where = (d => d.BenefitPaymentId == Guid.Empty);
					}
					else
						result_order = (d => d.BenefitPaymentId);
					break;

				case "coreparticipantbeneficiaryid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreParticipantBeneficiaryId))
							result_where = (d => d.CoreParticipantBeneficiaryId == _CoreParticipantBeneficiaryId);
					}
					else
						result_order = (d => d.CoreParticipantBeneficiaryId);
					break;

				case "createdat":
					if(is_where)
					{
						if (DateTime.TryParse(search, out var _CreatedAt))
							result_where = (d => d.CreatedAt == _CreatedAt);
					}
					else
						result_order = (d => d.CreatedAt);
					break;

				case "createdby":
					if(is_where)
					{
						result_where = (d => d.CreatedBy.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.CreatedBy);
					break;

				case "currentfactor":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _CurrentFactor))
							result_where = (d => d.CurrentFactor == _CurrentFactor);
					}
					else
						result_order = (d => d.CurrentFactor);
					break;

				case "dblastupdate":
					if(is_where)
					{
						if (DateTime.TryParse(search, out var _DbLastUpdate))
							result_where = (d => d.DbLastUpdate == _DbLastUpdate);
					}
					else
						result_order = (d => d.DbLastUpdate);
					break;

				case "dbuserhost":
					if(is_where)
					{
						result_where = (d => d.DbUserHost.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.DbUserHost);
					break;

				case "dbusername":
					if(is_where)
					{
						result_where = (d => d.DbUserName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.DbUserName);
					break;

				case "dbts":
					if(is_where)
					{
						result_where = (d => d.Dbts == System.Text.Encoding.UTF8.GetBytes(search));
					}
					else
						result_order = (d => d.Dbts);
					break;

				case "district":
					if(is_where)
					{
						result_where = (d => d.District.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.District);
					break;

				case "email":
					if(is_where)
					{
						result_where = (d => d.Email.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Email);
					break;

				case "employercontribution":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _EmployerContribution))
							result_where = (d => d.EmployerContribution == _EmployerContribution);
					}
					else
						result_order = (d => d.EmployerContribution);
					break;

				case "employmentstartdate":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _EmploymentStartDate))
							result_where = (d => d.EmploymentStartDate == _EmploymentStartDate);
					}
					else
						result_order = (d => d.EmploymentStartDate);
					break;

				case "idcardnumber":
					if(is_where)
					{
						result_where = (d => d.IdCardNumber.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.IdCardNumber);
					break;

				case "investmentreturn":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _InvestmentReturn))
							result_where = (d => d.InvestmentReturn == _InvestmentReturn);
					}
					else
						result_order = (d => d.InvestmentReturn);
					break;

				case "lengthofserviceyears":
					if(is_where)
					{
						if (int.TryParse(search, out var _LengthOfServiceYears))
							result_where = (d => d.LengthOfServiceYears == _LengthOfServiceYears);
					}
					else
						result_order = (d => d.LengthOfServiceYears);
					break;

				case "lumpsumamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _LumpSumAmount))
							result_where = (d => d.LumpSumAmount == _LumpSumAmount);
					}
					else
						result_order = (d => d.LumpSumAmount);
					break;

				case "lumpsumfactor":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _LumpSumFactor))
							result_where = (d => d.LumpSumFactor == _LumpSumFactor);
					}
					else
						result_order = (d => d.LumpSumFactor);
					break;

				case "lumpsumpensiondeduction":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _LumpSumPensionDeduction))
							result_where = (d => d.LumpSumPensionDeduction == _LumpSumPensionDeduction);
					}
					else
						result_order = (d => d.LumpSumPensionDeduction);
					break;

				case "lumpsumpercentage":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _LumpSumPercentage))
							result_where = (d => d.LumpSumPercentage == _LumpSumPercentage);
					}
					else
						result_order = (d => d.LumpSumPercentage);
					break;

				case "mobilephone":
					if(is_where)
					{
						result_where = (d => d.MobilePhone.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MobilePhone);
					break;

				case "monthlypensionbenefit":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _MonthlyPensionBenefit))
							result_where = (d => d.MonthlyPensionBenefit == _MonthlyPensionBenefit);
					}
					else
						result_order = (d => d.MonthlyPensionBenefit);
					break;

				case "municipal":
					if(is_where)
					{
						result_where = (d => d.Municipal.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Municipal);
					break;

				case "mvbeneficiaryrelation":
					if(is_where)
					{
						result_where = (d => d.MvBeneficiaryRelation.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvBeneficiaryRelation);
					break;

				case "name":
					if(is_where)
					{
						result_where = (d => d.Name.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Name);
					break;

				case "participantcontribution":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _ParticipantContribution))
							result_where = (d => d.ParticipantContribution == _ParticipantContribution);
					}
					else
						result_order = (d => d.ParticipantContribution);
					break;

				case "participanttype":
					if(is_where)
					{
						result_where = (d => d.ParticipantType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.ParticipantType);
					break;

				case "paymentmethodtype":
					if(is_where)
					{
						result_where = (d => d.PaymentMethodType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.PaymentMethodType);
					break;

				case "paymentperiodmonths":
					if(is_where)
					{
						if (int.TryParse(search, out var _PaymentPeriodMonths))
							result_where = (d => d.PaymentPeriodMonths == _PaymentPeriodMonths);
					}
					else
						result_order = (d => d.PaymentPeriodMonths);
					break;

				case "pensionbenefit":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _PensionBenefit))
							result_where = (d => d.PensionBenefit == _PensionBenefit);
					}
					else
						result_order = (d => d.PensionBenefit);
					break;

				case "pensionbenefitdeduction":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _PensionBenefitDeduction))
							result_where = (d => d.PensionBenefitDeduction == _PensionBenefitDeduction);
					}
					else
						result_order = (d => d.PensionBenefitDeduction);
					break;

				case "periodicamountpermonth":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _PeriodicAmountPerMonth))
							result_where = (d => d.PeriodicAmountPerMonth == _PeriodicAmountPerMonth);
					}
					else
						result_order = (d => d.PeriodicAmountPerMonth);
					break;

				case "periodicpaymenttype":
					if(is_where)
					{
						result_where = (d => d.PeriodicPaymentType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.PeriodicPaymentType);
					break;

				case "periodicpensiondeduction":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _PeriodicPensionDeduction))
							result_where = (d => d.PeriodicPensionDeduction == _PeriodicPensionDeduction);
					}
					else
						result_order = (d => d.PeriodicPensionDeduction);
					break;

				case "periodicpercentage":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _PeriodicPercentage))
							result_where = (d => d.PeriodicPercentage == _PeriodicPercentage);
					}
					else
						result_order = (d => d.PeriodicPercentage);
					break;

				case "phdp":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _PhDp))
							result_where = (d => d.PhDp == _PhDp);
					}
					else
						result_order = (d => d.PhDp);
					break;

				case "province":
					if(is_where)
					{
						result_where = (d => d.Province.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Province);
					break;

				case "ptkpstatusid":
					if(is_where)
					{
						if (long.TryParse(search, out var _PtkpstatusId))
							result_where = (d => d.PtkpstatusId == _PtkpstatusId);
					}
					else
						result_order = (d => d.PtkpstatusId);
					break;

				case "relation":
					if(is_where)
					{
						result_where = (d => d.Relation.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Relation);
					break;

				case "rewardfactor":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _RewardFactor))
							result_where = (d => d.RewardFactor == _RewardFactor);
					}
					else
						result_order = (d => d.RewardFactor);
					break;

				case "rt":
					if(is_where)
					{
						result_where = (d => d.Rt.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Rt);
					break;

				case "rw":
					if(is_where)
					{
						result_where = (d => d.Rw.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Rw);
					break;

				case "tin":
					if(is_where)
					{
						result_where = (d => d.Tin.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Tin);
					break;

				case "totallumpsumpensionbenefit":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _TotalLumpSumPensionBenefit))
							result_where = (d => d.TotalLumpSumPensionBenefit == _TotalLumpSumPensionBenefit);
					}
					else
						result_order = (d => d.TotalLumpSumPensionBenefit);
					break;

				case "totalpensionbenefit":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _TotalPensionBenefit))
							result_where = (d => d.TotalPensionBenefit == _TotalPensionBenefit);
					}
					else
						result_order = (d => d.TotalPensionBenefit);
					break;

				case "totalperiodicpensionbenefit":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _TotalPeriodicPensionBenefit))
							result_where = (d => d.TotalPeriodicPensionBenefit == _TotalPeriodicPensionBenefit);
					}
					else
						result_order = (d => d.TotalPeriodicPensionBenefit);
					break;

				case "updatedat":
					if(is_where)
					{
						if (DateTime.TryParse(search, out var _UpdatedAt))
							result_where = (d => d.UpdatedAt == _UpdatedAt);
					}
					else
						result_order = (d => d.UpdatedAt);
					break;

				case "updatedby":
					if(is_where)
					{
						result_where = (d => d.UpdatedBy.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.UpdatedBy);
					break;

				case "urbanvillage":
					if(is_where)
					{
						result_where = (d => d.UrbanVillage.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.UrbanVillage);
					break;

				case "voluntarycontribution":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _VoluntaryContribution))
							result_where = (d => d.VoluntaryContribution == _VoluntaryContribution);
					}
					else
						result_order = (d => d.VoluntaryContribution);
					break;

				case "zipcode":
					if(is_where)
					{
						result_where = (d => d.ZipCode.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.ZipCode);
					break;


            }
        }
        return (result_where, result_order);
    }
    #endregion
}

