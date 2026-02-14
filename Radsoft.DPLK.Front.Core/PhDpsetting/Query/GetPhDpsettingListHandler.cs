using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetPhDpsettingListRequest : ListRequest,IListRequest<GetPhDpsettingListRequest>,IRequest<ListResponse<PhDpsettingResponse>>
{
}

internal class GetPhDpsettingListHandler : IRequestHandler<GetPhDpsettingListRequest, ListResponse<PhDpsettingResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetPhDpsettingListHandler(
        ILogger<GetPhDpsettingListHandler> logger,
        IMapper mapper,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<ListResponse<PhDpsettingResponse>> Handle(GetPhDpsettingListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<PhDpsettingResponse> result = new ListResponse<PhDpsettingResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.PhDpsetting>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.PhDpsetting, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.PhDpsetting, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.PhDpsettingId);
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
                var mvGrade = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Grade));
                var mvPosition = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Position));

                foreach (var item in data_list)
                {
                    var obj = _Mapper.Map<PhDpsettingResponse>(item);

                    obj.Grade = mvGrade.ToReference(item.MvGrade);
                    obj.Position = mvPosition.ToReference(item.MvPosition);

                    result.List.Add(obj);
                }
            }

			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List PhDpsetting {request}", request);
            result.Error("Failed Get List PhDpsetting", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.PhDpsetting, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.PhDpsetting, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.PhDpsetting, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.PhDpsetting, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "phdpsettingid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _PhDpsettingId))
							result_where = (d => d.PhDpsettingId == _PhDpsettingId);
						else
							result_where = (d => d.PhDpsettingId == Guid.Empty);
					}
					else
						result_order = (d => d.PhDpsettingId);
					break;

				case "basicsalary":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _BasicSalary))
							result_where = (d => d.BasicSalary == _BasicSalary);
					}
					else
						result_order = (d => d.BasicSalary);
					break;

				case "coreorganizationid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreOrganizationId))
							result_where = (d => d.CoreOrganizationId == _CoreOrganizationId);
					}
					else
						result_order = (d => d.CoreOrganizationId);
					break;

				case "corephdpsettingid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CorePhDpsettingId))
							result_where = (d => d.CorePhDpsettingId == _CorePhDpsettingId);
					}
					else
						result_order = (d => d.CorePhDpsettingId);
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

				case "mvgrade":
					if(is_where)
					{
						result_where = (d => d.MvGrade.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvGrade);
					break;

				case "mvposition":
					if(is_where)
					{
						result_where = (d => d.MvPosition.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvPosition);
					break;

				case "phdp":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _Phdp))
							result_where = (d => d.Phdp == _Phdp);
					}
					else
						result_order = (d => d.Phdp);
					break;

				case "status":
					if(is_where)
					{
						result_where = (d => d.Status.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Status);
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

