using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetMasterValueListRequest : ListRequest,IListRequest<GetMasterValueListRequest>,IRequest<ListResponse<MasterValueResponse>>
{
}

internal class GetMasterValueListHandler : IRequestHandler<GetMasterValueListRequest, ListResponse<MasterValueResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetMasterValueListHandler(
        ILogger<GetMasterValueListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<MasterValueResponse>> Handle(GetMasterValueListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<MasterValueResponse> result = new ListResponse<MasterValueResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.MasterValue>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.MasterValue, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.MasterValue, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.MasterValueId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<MasterValueResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List MasterValue {request}", request);
            result.Error("Failed Get List MasterValue", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.MasterValue, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.MasterValue, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.MasterValue, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.MasterValue, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "mastervalueid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _MasterValueId))
							result_where = (d => d.MasterValueId == _MasterValueId);
						else
							result_where = (d => d.MasterValueId == Guid.Empty);
					}
					else
						result_order = (d => d.MasterValueId);
					break;

				case "code":
					if(is_where)
					{
						result_where = (d => d.Code.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Code);
					break;

				case "coremastervalueid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreMasterValueId))
							result_where = (d => d.CoreMasterValueId == _CoreMasterValueId);
					}
					else
						result_order = (d => d.CoreMasterValueId);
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

				case "isdeleted":
					if(is_where)
					{
						if (bool.TryParse(search, out var _IsDeleted))
							result_where = (d => d.IsDeleted == _IsDeleted);
					}
					else
						result_order = (d => d.IsDeleted);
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

				case "parentid":
					if(is_where)
					{
						if (long.TryParse(search, out var _ParentId))
							result_where = (d => d.ParentId == _ParentId);
					}
					else
						result_order = (d => d.ParentId);
					break;

				case "type":
					if(is_where)
					{
						result_where = (d => d.Type.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Type);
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

				case "v1":
					if(is_where)
					{
						result_where = (d => d.V1.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.V1);
					break;

				case "v2":
					if(is_where)
					{
						result_where = (d => d.V2.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.V2);
					break;

				case "v3":
					if(is_where)
					{
						result_where = (d => d.V3.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.V3);
					break;

				case "v4":
					if(is_where)
					{
						result_where = (d => d.V4.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.V4);
					break;

				case "v5":
					if(is_where)
					{
						result_where = (d => d.V5.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.V5);
					break;


            }
        }
        return (result_where, result_order);
    }
    #endregion
}

