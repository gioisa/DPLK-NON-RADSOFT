using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetUserPasswordListRequest : ListRequest,IListRequest<GetUserPasswordListRequest>,IRequest<ListResponse<UserPasswordResponse>>
{
}

internal class GetUserPasswordListHandler : IRequestHandler<GetUserPasswordListRequest, ListResponse<UserPasswordResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetUserPasswordListHandler(
        ILogger<GetUserPasswordListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<UserPasswordResponse>> Handle(GetUserPasswordListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<UserPasswordResponse> result = new ListResponse<UserPasswordResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.UserPassword>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.UserPassword, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.UserPassword, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.UserPasswordId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<UserPasswordResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List UserPassword {request}", request);
            result.Error("Failed Get List UserPassword", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.UserPassword, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.UserPassword, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.UserPassword, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.UserPassword, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "userpasswordid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _UserPasswordId))
							result_where = (d => d.UserPasswordId == _UserPasswordId);
						else
							result_where = (d => d.UserPasswordId == Guid.Empty);
					}
					else
						result_order = (d => d.UserPasswordId);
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

				case "passwordhash":
					if(is_where)
					{
						result_where = (d => d.PasswordHash.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.PasswordHash);
					break;

				case "useraccountid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _UserAccountId))
							result_where = (d => d.UserAccountId == _UserAccountId);
						else
							result_where = (d => d.UserAccountId == Guid.Empty);
					}
					else
						result_order = (d => d.UserAccountId);
					break;


            }
        }
        return (result_where, result_order);
    }
    #endregion
}

