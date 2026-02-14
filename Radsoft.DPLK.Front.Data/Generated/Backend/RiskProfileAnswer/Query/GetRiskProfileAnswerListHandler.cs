using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetRiskProfileAnswerListRequest : ListRequest,IListRequest<GetRiskProfileAnswerListRequest>,IRequest<ListResponse<RiskProfileAnswerResponse>>
{
}

internal class GetRiskProfileAnswerListHandler : IRequestHandler<GetRiskProfileAnswerListRequest, ListResponse<RiskProfileAnswerResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetRiskProfileAnswerListHandler(
        ILogger<GetRiskProfileAnswerListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<RiskProfileAnswerResponse>> Handle(GetRiskProfileAnswerListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<RiskProfileAnswerResponse> result = new ListResponse<RiskProfileAnswerResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.RiskProfileAnswer>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileAnswer, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileAnswer, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.RiskProfileAnswerId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<RiskProfileAnswerResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List RiskProfileAnswer {request}", request);
            result.Error("Failed Get List RiskProfileAnswer", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileAnswer, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileAnswer, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileAnswer, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileAnswer, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "riskprofileanswerid":
					if(is_where)
					{
						if (long.TryParse(search, out var _RiskProfileAnswerId))
							result_where = (d => d.RiskProfileAnswerId == _RiskProfileAnswerId);
					}
					else
						result_order = (d => d.RiskProfileAnswerId);
					break;

				case "answer":
					if(is_where)
					{
						result_where = (d => d.Answer.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Answer);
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

				case "description":
					if(is_where)
					{
						result_where = (d => d.Description.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Description);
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

				case "riskprofilequestionid":
					if(is_where)
					{
						if (long.TryParse(search, out var _RiskProfileQuestionId))
							result_where = (d => d.RiskProfileQuestionId == _RiskProfileQuestionId);
					}
					else
						result_order = (d => d.RiskProfileQuestionId);
					break;

				case "score":
					if(is_where)
					{
						if (int.TryParse(search, out var _Score))
							result_where = (d => d.Score == _Score);
					}
					else
						result_order = (d => d.Score);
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

