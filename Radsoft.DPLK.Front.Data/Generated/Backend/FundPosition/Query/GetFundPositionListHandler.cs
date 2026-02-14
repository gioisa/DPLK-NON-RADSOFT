using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetFundPositionListRequest : ListRequest,IListRequest<GetFundPositionListRequest>,IRequest<ListResponse<FundPositionResponse>>
{
}

internal class GetFundPositionListHandler : IRequestHandler<GetFundPositionListRequest, ListResponse<FundPositionResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetFundPositionListHandler(
        ILogger<GetFundPositionListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<FundPositionResponse>> Handle(GetFundPositionListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<FundPositionResponse> result = new ListResponse<FundPositionResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.FundPosition>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.FundPosition, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.FundPosition, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.FundPositionId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<FundPositionResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List FundPosition {request}", request);
            result.Error("Failed Get List FundPosition", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.FundPosition, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.FundPosition, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.FundPosition, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.FundPosition, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "fundpositionid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _FundPositionId))
							result_where = (d => d.FundPositionId == _FundPositionId);
						else
							result_where = (d => d.FundPositionId == Guid.Empty);
					}
					else
						result_order = (d => d.FundPositionId);
					break;

				case "amount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _Amount))
							result_where = (d => d.Amount == _Amount);
					}
					else
						result_order = (d => d.Amount);
					break;

				case "avgprice":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _AvgPrice))
							result_where = (d => d.AvgPrice == _AvgPrice);
					}
					else
						result_order = (d => d.AvgPrice);
					break;

				case "coreenddaytrailsid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreEndDayTrailsId))
							result_where = (d => d.CoreEndDayTrailsId == _CoreEndDayTrailsId);
					}
					else
						result_order = (d => d.CoreEndDayTrailsId);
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

				case "corefundpositionid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreFundPositionId))
							result_where = (d => d.CoreFundPositionId == _CoreFundPositionId);
					}
					else
						result_order = (d => d.CoreFundPositionId);
					break;

				case "coreparticipantid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreParticipantId))
							result_where = (d => d.CoreParticipantId == _CoreParticipantId);
					}
					else
						result_order = (d => d.CoreParticipantId);
					break;

				case "coreproductid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreProductId))
							result_where = (d => d.CoreProductId == _CoreProductId);
					}
					else
						result_order = (d => d.CoreProductId);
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

				case "date":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _Date))
							result_where = (d => d.Date == _Date);
					}
					else
						result_order = (d => d.Date);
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

				case "employeramount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _EmployerAmount))
							result_where = (d => d.EmployerAmount == _EmployerAmount);
					}
					else
						result_order = (d => d.EmployerAmount);
					break;

				case "employermarketvalue":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _EmployerMarketValue))
							result_where = (d => d.EmployerMarketValue == _EmployerMarketValue);
					}
					else
						result_order = (d => d.EmployerMarketValue);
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

				case "employerunrealized":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _EmployerUnrealized))
							result_where = (d => d.EmployerUnrealized == _EmployerUnrealized);
					}
					else
						result_order = (d => d.EmployerUnrealized);
					break;

				case "marketvalue":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _MarketValue))
							result_where = (d => d.MarketValue == _MarketValue);
					}
					else
						result_order = (d => d.MarketValue);
					break;

				case "nav":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _Nav))
							result_where = (d => d.Nav == _Nav);
					}
					else
						result_order = (d => d.Nav);
					break;

				case "participanttype":
					if(is_where)
					{
						result_where = (d => d.ParticipantType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.ParticipantType);
					break;

				case "sourceoffundtype":
					if(is_where)
					{
						result_where = (d => d.SourceOfFundType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.SourceOfFundType);
					break;

				case "status":
					if(is_where)
					{
						result_where = (d => d.Status.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Status);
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

				case "unrealized":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _Unrealized))
							result_where = (d => d.Unrealized == _Unrealized);
					}
					else
						result_order = (d => d.Unrealized);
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

