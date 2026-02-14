using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetInvestmentTransferItemListRequest : ListRequest,IListRequest<GetInvestmentTransferItemListRequest>,IRequest<ListResponse<InvestmentTransferItemResponse>>
{
}

internal class GetInvestmentTransferItemListHandler : IRequestHandler<GetInvestmentTransferItemListRequest, ListResponse<InvestmentTransferItemResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetInvestmentTransferItemListHandler(
        ILogger<GetInvestmentTransferItemListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<InvestmentTransferItemResponse>> Handle(GetInvestmentTransferItemListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<InvestmentTransferItemResponse> result = new ListResponse<InvestmentTransferItemResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.InvestmentTransferItemId);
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
                List<long?> fundIds = [.. data_list.Select(a => a.CoreFundId).Distinct(), .. data_list.Select(a => a.CoreFundToId).Distinct()];
                var funds = await _Context.Entity<Data.Model.Fund>()
                    .Where(a => fundIds.Contains(a.CoreFundId))
                    .Select(a => new
                    {
                        a.CoreFundId,
                        a.FundCode,
                        a.Name
                    })
                    .AsNoTracking()
                    .ToListAsync();


                foreach (var item in data_list)
                {
                    var obj = _Mapper.Map<InvestmentTransferItemResponse>(item);

                    if (item.CoreFundId.HasValue)
                    {
                        var objFund = funds.Where(a => a.CoreFundId == item.CoreFundId).FirstOrDefault();
                        obj.FundCode = objFund?.FundCode;
                        obj.FundName = objFund?.Name;
                    }

                    if (item.CoreFundToId.HasValue)
                    {
                        var objFundTo = funds.Where(a => a.CoreFundId == item.CoreFundToId).FirstOrDefault();
                        obj.FundToCode = objFundTo?.FundCode;
                        obj.FundToName = objFundTo?.Name;
                    }

                    result.List.Add(obj);
                }
            }

			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List InvestmentTransferItem {request}", request);
            result.Error("Failed Get List InvestmentTransferItem", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "investmenttransferitemid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _InvestmentTransferItemId))
							result_where = (d => d.InvestmentTransferItemId == _InvestmentTransferItemId);
						else
							result_where = (d => d.InvestmentTransferItemId == Guid.Empty);
					}
					else
						result_order = (d => d.InvestmentTransferItemId);
					break;

				case "corefundid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreFundId))
							result_where = (d => d.CoreFundId == _CoreFundId);
					}
					else
						result_order = (d => d.CoreFundId);
					break;

				case "corefundtoid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreFundToId))
							result_where = (d => d.CoreFundToId == _CoreFundToId);
					}
					else
						result_order = (d => d.CoreFundToId);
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

				case "employerunit":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _EmployerUnit))
							result_where = (d => d.EmployerUnit == _EmployerUnit);
					}
					else
						result_order = (d => d.EmployerUnit);
					break;

				case "employerunitmaxlimit":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _EmployerUnitMaxLimit))
							result_where = (d => d.EmployerUnitMaxLimit == _EmployerUnitMaxLimit);
					}
					else
						result_order = (d => d.EmployerUnitMaxLimit);
					break;

				case "grossamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _GrossAmount))
							result_where = (d => d.GrossAmount == _GrossAmount);
					}
					else
						result_order = (d => d.GrossAmount);
					break;

				case "grossamountmaxlimit":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _GrossAmountMaxLimit))
							result_where = (d => d.GrossAmountMaxLimit == _GrossAmountMaxLimit);
					}
					else
						result_order = (d => d.GrossAmountMaxLimit);
					break;

				case "investmenttransferid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _InvestmentTransferId))
							result_where = (d => d.InvestmentTransferId == _InvestmentTransferId);
						else
							result_where = (d => d.InvestmentTransferId == Guid.Empty);
					}
					else
						result_order = (d => d.InvestmentTransferId);
					break;

				case "isdeleted":
					if(is_where)
					{
						if (bool.TryParse(search, out var _IsDeleted))
							result_where = (d => d.IsDeleted == _IsDeleted);
					}
					else
						result_order = (d => d.IsDeleted);
					break;

				case "netamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _NetAmount))
							result_where = (d => d.NetAmount == _NetAmount);
					}
					else
						result_order = (d => d.NetAmount);
					break;

				case "transferfeeamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _TransferFeeAmount))
							result_where = (d => d.TransferFeeAmount == _TransferFeeAmount);
					}
					else
						result_order = (d => d.TransferFeeAmount);
					break;

				case "unit":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _Unit))
							result_where = (d => d.Unit == _Unit);
					}
					else
						result_order = (d => d.Unit);
					break;

				case "unitmaxlimit":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _UnitMaxLimit))
							result_where = (d => d.UnitMaxLimit == _UnitMaxLimit);
					}
					else
						result_order = (d => d.UnitMaxLimit);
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

