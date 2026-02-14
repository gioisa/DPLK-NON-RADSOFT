using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetRiskProfileQuestionListRequest : ListRequest,IListRequest<GetRiskProfileQuestionListRequest>,IRequest<ListResponse<RiskProfileQuestionResponse>>
{
}

internal class GetRiskProfileQuestionListHandler : IRequestHandler<GetRiskProfileQuestionListRequest, ListResponse<RiskProfileQuestionResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetRiskProfileQuestionListHandler(
        ILogger<GetRiskProfileQuestionListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<RiskProfileQuestionResponse>> Handle(GetRiskProfileQuestionListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<RiskProfileQuestionResponse> result = new ListResponse<RiskProfileQuestionResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion, bool>>> where = [];
			
            if (request.Filter != null && request.Filter.Count > 0)
			{
                var additionalFilter = request.Filter.Where(d => d.Field.Trim().ToLower() == "additional_filter").FirstOrDefault();
                if (additionalFilter != null)
                {
                    switch (additionalFilter.Search.Trim().ToLower())
                    {
                        case "with_answer":
                            query = query
                                .Include(d => d.RiskProfileAnswer)
                                .AsQueryable();
                            break;
                    }
                }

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
					query = query.OrderBy(d=>d.RiskProfileQuestionId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query.ToListAsync();

			result.List = _Mapper.Map<List<RiskProfileQuestionResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List RiskProfileQuestion {request}", request);
            result.Error("Failed Get List RiskProfileQuestion", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "riskprofilequestionid":
					if(is_where)
					{
						if (long.TryParse(search, out var _RiskProfileQuestionId))
							result_where = (d => d.RiskProfileQuestionId == _RiskProfileQuestionId);
					}
					else
						result_order = (d => d.RiskProfileQuestionId);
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

				case "ordinal":
					if(is_where)
					{
						if (int.TryParse(search, out var _Ordinal))
							result_where = (d => d.Ordinal == _Ordinal);
					}
					else
						result_order = (d => d.Ordinal);
					break;

				case "question":
					if(is_where)
					{
						result_where = (d => d.Question.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Question);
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

