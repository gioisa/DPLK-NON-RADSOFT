using LinqKit;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetRepositoryListRequest : ListRequest,IListRequest<GetRepositoryListRequest>,IRequest<ListResponse<RepositoryResponse>>
{
}

internal class GetRepositoryListHandler : IRequestHandler<GetRepositoryListRequest, ListResponse<RepositoryResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetRepositoryListHandler(
        ILogger<GetRepositoryListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<RepositoryResponse>> Handle(GetRepositoryListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<RepositoryResponse> result = new ListResponse<RepositoryResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.Repository>()
                .Select(a => new Data.Model.Repository
                {
                    CreatedAt = a.CreatedAt,
                    CreatedBy = a.CreatedBy,
                    RepositoryId = a.RepositoryId,
                    Code = a.Code,
                    ModulId = a.ModulId,
                    Modul = a.Modul,
                    FileName = a.FileName,
                    Description = a.Description,
                    Extension = a.Extension,
                    MimeType = a.MimeType
                })
                .AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.Repository, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.Repository, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.RepositoryId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<RepositoryResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List Repository {request}", request);
            result.Error("Failed Get List Repository", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.Repository, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.Repository, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.Repository, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.Repository, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "repositoryid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _RepositoryId))
							result_where = (d => d.RepositoryId == _RepositoryId);
						else
							result_where = (d => d.RepositoryId == Guid.Empty);
					}
					else
						result_order = (d => d.RepositoryId);
					break;

				case "base64":
					if(is_where)
					{
						result_where = (d => d.Base64.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Base64);
					break;

				case "code":
					if(is_where)
					{
						result_where = (d => d.Code.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Code);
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

				case "extension":
					if(is_where)
					{
						result_where = (d => d.Extension.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Extension);
					break;

				case "filename":
					if(is_where)
					{
						result_where = (d => d.FileName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.FileName);
					break;

				case "mimetype":
					if(is_where)
					{
						result_where = (d => d.MimeType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MimeType);
					break;

				case "modul":
					if(is_where)
					{
						result_where = (d => d.Modul.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Modul);
					break;

				case "modulid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _ModulId))
							result_where = (d => d.ModulId == _ModulId);
						else
							result_where = (d => d.ModulId == Guid.Empty);
					}
					else
						result_order = (d => d.ModulId);
					break;
                case "moduls":
                    if (is_where)
                    {
                        var moduls = JsonConvert.DeserializeObject<List<string>>(search);
                        result_where = (d => moduls.Contains(d.Modul.Trim().ToLower()));
                    }
                    else
                        result_order = (d => d.Modul);
                    break;
                case "moduls_startwith":
                    if (is_where)
                    {
                        var list = JsonConvert.DeserializeObject<List<string>>(search);
                        var predicate = PredicateBuilder.New<Data.Model.Repository>(false);
                        foreach (var item in list)
                        {
                            predicate = predicate.Or(_ => _.Modul.Trim().ToLower().StartsWith(item));
                        }

                        result_where = predicate;
                    }
                    break;

            }
        }
        return (result_where, result_order);
    }
    #endregion
}

