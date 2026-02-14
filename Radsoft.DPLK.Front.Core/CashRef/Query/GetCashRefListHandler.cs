using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetCashRefListRequest : ListRequest,IListRequest<GetCashRefListRequest>,IRequest<ListResponse<CashRefResponse>>
{
}

internal class GetCashRefListHandler : IRequestHandler<GetCashRefListRequest, ListResponse<CashRefResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetCashRefListHandler(
        ILogger<GetCashRefListHandler> logger,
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

    public async Task<ListResponse<CashRefResponse>> Handle(GetCashRefListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<CashRefResponse> result = new ListResponse<CashRefResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.CashRef>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.CashRef, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.CashRef, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.CashRefId);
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
                var coreBankBranchIds = data_list.Select(a => a.CoreBankBranchId).Distinct().ToList();
                var mvCurrency = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Currency));
                var banks = await _Context.Entity<Data.Model.Bank>()
                    .Where(a => coreBankIds.Contains(a.CoreBankId))
                    .Select(a => new
                    {
                        a.CoreBankId,
                        a.Name
                    })
                    .AsNoTracking()
                    .ToListAsync();
                var bankBranchs = await _Context.Entity<Data.Model.BankBranch>()
                    .Where(a => coreBankBranchIds.Contains(a.CoreBankBranchId))
                    .Select(a => new
                    {
                        a.CoreBankBranchId,
                        a.Name
                    })
                    .AsNoTracking()
                    .ToListAsync();

                foreach (var item in data_list)
                {
                    var obj = _Mapper.Map<CashRefResponse>(item);

                    obj.Currency = mvCurrency.ToReference(item.MvCurrency);
                    obj.BankName = banks.Where(a => a.CoreBankId == item.CoreBankId).Select(a => a.Name).FirstOrDefault();
                    obj.BankBranchName = bankBranchs.Where(a => a.CoreBankBranchId == item.CoreBankBranchId).Select(a => a.Name).FirstOrDefault();

                    result.List.Add(obj);
                }
            }

			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List CashRef {request}", request);
            result.Error("Failed Get List CashRef", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.CashRef, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.CashRef, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.CashRef, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.CashRef, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "cashrefid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _CashRefId))
							result_where = (d => d.CashRefId == _CashRefId);
						else
							result_where = (d => d.CashRefId == Guid.Empty);
					}
					else
						result_order = (d => d.CashRefId);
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

				case "corebankbranchid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreBankBranchId))
							result_where = (d => d.CoreBankBranchId == _CoreBankBranchId);
					}
					else
						result_order = (d => d.CoreBankBranchId);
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

				case "corecashrefid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreCashRefId))
							result_where = (d => d.CoreCashRefId == _CoreCashRefId);
					}
					else
						result_order = (d => d.CoreCashRefId);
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

				case "mvcurrency":
					if(is_where)
					{
						result_where = (d => d.MvCurrency.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvCurrency);
					break;

				case "name":
					if(is_where)
					{
						result_where = (d => d.Name.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Name);
					break;

				case "status":
					if(is_where)
					{
						result_where = (d => d.Status.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Status);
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

                case "search":
                    if (is_where)
                    {
                        result_where = (d =>
                            d.Name.Trim().ToLower().Contains(search) ||
                            d.BankAccountName.Trim().ToLower().Contains(search) ||
                            d.BankAccountNumber.Trim().ToLower().Contains(search) ||
                            _Context.Entity<Data.Model.Bank>()
                                .Any(a =>
                                    a.CoreBankId == d.CoreBankId &&
                                    a.Name.Trim().ToLower().Contains(search)
                                )
                        );
                    }
                    break;
            }
        }
        return (result_where, result_order);
    }
    #endregion
}

