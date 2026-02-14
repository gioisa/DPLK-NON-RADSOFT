using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetMapUserAccountParticipantListRequest : ListRequest,IListRequest<GetMapUserAccountParticipantListRequest>,IRequest<ListResponse<MapUserAccountParticipantResponse>>
{
}

internal class GetMapUserAccountParticipantListHandler : IRequestHandler<GetMapUserAccountParticipantListRequest, ListResponse<MapUserAccountParticipantResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetMapUserAccountParticipantListHandler(
        ILogger<GetMapUserAccountParticipantListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<MapUserAccountParticipantResponse>> Handle(GetMapUserAccountParticipantListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<MapUserAccountParticipantResponse> result = new ListResponse<MapUserAccountParticipantResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.MapUserAccountParticipant>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.MapUserAccountParticipant, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.MapUserAccountParticipant, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.MapUserAccountParticipantId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<MapUserAccountParticipantResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List MapUserAccountParticipant {request}", request);
            result.Error("Failed Get List MapUserAccountParticipant", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.MapUserAccountParticipant, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.MapUserAccountParticipant, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.MapUserAccountParticipant, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.MapUserAccountParticipant, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "mapuseraccountparticipantid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _MapUserAccountParticipantId))
							result_where = (d => d.MapUserAccountParticipantId == _MapUserAccountParticipantId);
						else
							result_where = (d => d.MapUserAccountParticipantId == Guid.Empty);
					}
					else
						result_order = (d => d.MapUserAccountParticipantId);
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

				case "dataparticipantid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _DataParticipantId))
							result_where = (d => d.DataParticipantId == _DataParticipantId);
						else
							result_where = (d => d.DataParticipantId == Guid.Empty);
					}
					else
						result_order = (d => d.DataParticipantId);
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

				case "ispic":
					if(is_where)
					{
						if (bool.TryParse(search, out var _IsPic))
							result_where = (d => d.IsPic == _IsPic);
					}
					else
						result_order = (d => d.IsPic);
					break;

				case "participantid":
					if(is_where)
					{
						if (long.TryParse(search, out var _ParticipantId))
							result_where = (d => d.ParticipantId == _ParticipantId);
					}
					else
						result_order = (d => d.ParticipantId);
					break;

				case "participantmemberid":
					if(is_where)
					{
						if (long.TryParse(search, out var _ParticipantMemberId))
							result_where = (d => d.ParticipantMemberId == _ParticipantMemberId);
					}
					else
						result_order = (d => d.ParticipantMemberId);
					break;

				case "participanttype":
					if(is_where)
					{
						result_where = (d => d.ParticipantType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.ParticipantType);
					break;

				case "statusparticipant":
					if(is_where)
					{
						result_where = (d => d.StatusParticipant.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.StatusParticipant);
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

