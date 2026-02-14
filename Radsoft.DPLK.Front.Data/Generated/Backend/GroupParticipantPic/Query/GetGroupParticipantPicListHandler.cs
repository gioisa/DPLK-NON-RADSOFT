using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantPicListRequest : ListRequest,IListRequest<GetGroupParticipantPicListRequest>,IRequest<ListResponse<GroupParticipantPicResponse>>
{
}

internal class GetGroupParticipantPicListHandler : IRequestHandler<GetGroupParticipantPicListRequest, ListResponse<GroupParticipantPicResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantPicListHandler(
        ILogger<GetGroupParticipantPicListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<GroupParticipantPicResponse>> Handle(GetGroupParticipantPicListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<GroupParticipantPicResponse> result = new ListResponse<GroupParticipantPicResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantPic>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantPic, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantPic, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.GroupParticipantPicId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<GroupParticipantPicResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List GroupParticipantPic {request}", request);
            result.Error("Failed Get List GroupParticipantPic", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantPic, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantPic, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantPic, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantPic, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "groupparticipantpicid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _GroupParticipantPicId))
							result_where = (d => d.GroupParticipantPicId == _GroupParticipantPicId);
						else
							result_where = (d => d.GroupParticipantPicId == Guid.Empty);
					}
					else
						result_order = (d => d.GroupParticipantPicId);
					break;

				case "coregroupparticipantid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreGroupParticipantId))
							result_where = (d => d.CoreGroupParticipantId == _CoreGroupParticipantId);
					}
					else
						result_order = (d => d.CoreGroupParticipantId);
					break;

				case "coregroupparticipantpicid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreGroupParticipantPicId))
							result_where = (d => d.CoreGroupParticipantPicId == _CoreGroupParticipantPicId);
					}
					else
						result_order = (d => d.CoreGroupParticipantPicId);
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

				case "email":
					if(is_where)
					{
						result_where = (d => d.Email.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Email);
					break;

				case "groupparticipantid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _GroupParticipantId))
							result_where = (d => d.GroupParticipantId == _GroupParticipantId);
						else
							result_where = (d => d.GroupParticipantId == Guid.Empty);
					}
					else
						result_order = (d => d.GroupParticipantId);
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

				case "name":
					if(is_where)
					{
						result_where = (d => d.Name.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Name);
					break;

				case "nip":
					if(is_where)
					{
						result_where = (d => d.Nip.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Nip);
					break;

				case "phone":
					if(is_where)
					{
						result_where = (d => d.Phone.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Phone);
					break;

				case "title":
					if(is_where)
					{
						result_where = (d => d.Title.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Title);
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

