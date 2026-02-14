using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetOrganizationListRequest : ListRequest,IListRequest<GetOrganizationListRequest>,IRequest<ListResponse<OrganizationResponse>>
{
}

internal class GetOrganizationListHandler : IRequestHandler<GetOrganizationListRequest, ListResponse<OrganizationResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetOrganizationListHandler(
        ILogger<GetOrganizationListHandler> logger,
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

    public async Task<ListResponse<OrganizationResponse>> Handle(GetOrganizationListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<OrganizationResponse> result = new ListResponse<OrganizationResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.Organization>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.Organization, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.Organization, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.OrganizationId);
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
                var mvCompanyAsset = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.CompanyAsset));
                var mvOrganizationType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.OrganizationType));
                var mvTypeOfEntity = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.TypeOfEntity));

                foreach (var item in data_list)
                {
                    var obj = _Mapper.Map<OrganizationResponse>(item);

                    result.List.Add(obj);
                }
            }

			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List Organization {request}", request);
            result.Error("Failed Get List Organization", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.Organization, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.Organization, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.Organization, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.Organization, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "organizationid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _OrganizationId))
							result_where = (d => d.OrganizationId == _OrganizationId);
						else
							result_where = (d => d.OrganizationId == Guid.Empty);
					}
					else
						result_order = (d => d.OrganizationId);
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

				case "coreorganizationparentid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreOrganizationParentId))
							result_where = (d => d.CoreOrganizationParentId == _CoreOrganizationParentId);
					}
					else
						result_order = (d => d.CoreOrganizationParentId);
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

				case "estdate":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _EstDate))
							result_where = (d => d.EstDate == _EstDate);
					}
					else
						result_order = (d => d.EstDate);
					break;

				case "estdeedno":
					if(is_where)
					{
						result_where = (d => d.EstDeedNo.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.EstDeedNo);
					break;

				case "level":
					if(is_where)
					{
						if (int.TryParse(search, out var _Level))
							result_where = (d => d.Level == _Level);
					}
					else
						result_order = (d => d.Level);
					break;

				case "licenseno":
					if(is_where)
					{
						result_where = (d => d.LicenseNo.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.LicenseNo);
					break;

				case "mvcompanyasset":
					if(is_where)
					{
						result_where = (d => d.MvCompanyAsset.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvCompanyAsset);
					break;

				case "mvorganizationtype":
					if(is_where)
					{
						result_where = (d => d.MvOrganizationType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvOrganizationType);
					break;

				case "mvtypeofentity":
					if(is_where)
					{
						result_where = (d => d.MvTypeOfEntity.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvTypeOfEntity);
					break;

				case "typeofentityother":
					if(is_where)
					{
						result_where = (d => d.TypeOfEntityOther.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.TypeOfEntityOther);
					break;

				case "notaryname":
					if(is_where)
					{
						result_where = (d => d.NotaryName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.NotaryName);
					break;

				case "organizationname":
					if(is_where)
					{
						result_where = (d => d.OrganizationName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.OrganizationName);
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

