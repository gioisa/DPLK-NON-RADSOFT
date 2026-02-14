using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetPph21ProgressiveRateListRequest : ListRequest,IListRequest<GetPph21ProgressiveRateListRequest>,IRequest<ListResponse<Pph21ProgressiveRateResponse>>
{
}

internal class GetPph21ProgressiveRateListHandler : IRequestHandler<GetPph21ProgressiveRateListRequest, ListResponse<Pph21ProgressiveRateResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetPph21ProgressiveRateListHandler(
        ILogger<GetPph21ProgressiveRateListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<Pph21ProgressiveRateResponse>> Handle(GetPph21ProgressiveRateListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<Pph21ProgressiveRateResponse> result = new ListResponse<Pph21ProgressiveRateResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.Pph21ProgressiveRateId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<Pph21ProgressiveRateResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List Pph21ProgressiveRate {request}", request);
            result.Error("Failed Get List Pph21ProgressiveRate", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "pph21progressiverateid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _Pph21ProgressiveRateId))
							result_where = (d => d.Pph21ProgressiveRateId == _Pph21ProgressiveRateId);
						else
							result_where = (d => d.Pph21ProgressiveRateId == Guid.Empty);
					}
					else
						result_order = (d => d.Pph21ProgressiveRateId);
					break;

				case "corepph21progressiverateid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CorePph21ProgressiveRateId))
							result_where = (d => d.CorePph21ProgressiveRateId == _CorePph21ProgressiveRateId);
					}
					else
						result_order = (d => d.CorePph21ProgressiveRateId);
					break;

				case "coretaxsettingid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreTaxSettingId))
							result_where = (d => d.CoreTaxSettingId == _CoreTaxSettingId);
					}
					else
						result_order = (d => d.CoreTaxSettingId);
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

				case "endvalue":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _EndValue))
							result_where = (d => d.EndValue == _EndValue);
					}
					else
						result_order = (d => d.EndValue);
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

				case "startvalue":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _StartValue))
							result_where = (d => d.StartValue == _StartValue);
					}
					else
						result_order = (d => d.StartValue);
					break;

				case "taxratepercent":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _TaxRatePercent))
							result_where = (d => d.TaxRatePercent == _TaxRatePercent);
					}
					else
						result_order = (d => d.TaxRatePercent);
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

