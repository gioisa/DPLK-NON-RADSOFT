using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetInsuranceCompaniesListRequest : ListRequest,IListRequest<GetInsuranceCompaniesListRequest>,IRequest<ListResponse<InsuranceCompaniesResponse>>
{
}

internal class GetInsuranceCompaniesListHandler : IRequestHandler<GetInsuranceCompaniesListRequest, ListResponse<InsuranceCompaniesResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetInsuranceCompaniesListHandler(
        ILogger<GetInsuranceCompaniesListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<InsuranceCompaniesResponse>> Handle(GetInsuranceCompaniesListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<InsuranceCompaniesResponse> result = new ListResponse<InsuranceCompaniesResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.InsuranceCompanies>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.InsuranceCompanies, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.InsuranceCompanies, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.InsuranceCompanyId);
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
                var coreBankIds = data_list.Select(a => a.CoreBankId).Distinct().ToList();
                var banks = await _Context.Entity<Data.Model.Bank>()
                    .Where(a => coreBankIds.Contains(a.CoreBankId))
                    .Select(a => new
                    {
                        a.CoreBankId,
                        a.Name
                    })
                    .AsNoTracking()
                    .ToListAsync();

                foreach (var item in data_list)
                {
                    var obj = _Mapper.Map<InsuranceCompaniesResponse>(item);

                    obj.BankName = banks.Where(a => a.CoreBankId == item.CoreBankId).Select(a => a.Name).FirstOrDefault();

                    result.List.Add(obj);
                }
            }

			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List InsuranceCompanies {request}", request);
            result.Error("Failed Get List InsuranceCompanies", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.InsuranceCompanies, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.InsuranceCompanies, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.InsuranceCompanies, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.InsuranceCompanies, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "insurancecompanyid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _InsuranceCompanyId))
							result_where = (d => d.InsuranceCompanyId == _InsuranceCompanyId);
						else
							result_where = (d => d.InsuranceCompanyId == Guid.Empty);
					}
					else
						result_order = (d => d.InsuranceCompanyId);
					break;

				case "accountholdername":
					if(is_where)
					{
						result_where = (d => d.AccountHolderName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AccountHolderName);
					break;

				case "accountnumber":
					if(is_where)
					{
						result_where = (d => d.AccountNumber.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AccountNumber);
					break;

				case "address":
					if(is_where)
					{
						result_where = (d => d.Address.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Address);
					break;

				case "bankbranch":
					if(is_where)
					{
						result_where = (d => d.BankBranch.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.BankBranch);
					break;

				case "businesslicensenumber":
					if(is_where)
					{
						result_where = (d => d.BusinessLicenseNumber.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.BusinessLicenseNumber);
					break;

				case "companyname":
					if(is_where)
					{
						result_where = (d => d.CompanyName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.CompanyName);
					break;

				case "corebankid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreBankId))
							result_where = (d => d.CoreBankId == _CoreBankId);
					}
					else
						result_order = (d => d.CoreBankId);
					break;

				case "coreinsurancecompanyid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreInsuranceCompanyId))
							result_where = (d => d.CoreInsuranceCompanyId == _CoreInsuranceCompanyId);
					}
					else
						result_order = (d => d.CoreInsuranceCompanyId);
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

				case "phonenumber":
					if(is_where)
					{
						result_where = (d => d.PhoneNumber.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.PhoneNumber);
					break;

				case "status":
					if(is_where)
					{
						result_where = (d => d.Status.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Status);
					break;

				case "taxnumber":
					if(is_where)
					{
						result_where = (d => d.TaxNumber.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.TaxNumber);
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


            }
        }
        return (result_where, result_order);
    }
    #endregion
}

