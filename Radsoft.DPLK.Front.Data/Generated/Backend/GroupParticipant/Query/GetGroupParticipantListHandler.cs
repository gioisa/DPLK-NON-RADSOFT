using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantListRequest : ListRequest,IListRequest<GetGroupParticipantListRequest>,IRequest<ListResponse<GroupParticipantResponse>>
{
}

internal class GetGroupParticipantListHandler : IRequestHandler<GetGroupParticipantListRequest, ListResponse<GroupParticipantResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantListHandler(
        ILogger<GetGroupParticipantListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<GroupParticipantResponse>> Handle(GetGroupParticipantListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<GroupParticipantResponse> result = new ListResponse<GroupParticipantResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipant>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipant, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipant, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.GroupParticipantId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<GroupParticipantResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List GroupParticipant {request}", request);
            result.Error("Failed Get List GroupParticipant", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipant, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipant, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipant, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipant, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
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

				case "coregroupparticipantid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreGroupParticipantId))
							result_where = (d => d.CoreGroupParticipantId == _CoreGroupParticipantId);
					}
					else
						result_order = (d => d.CoreGroupParticipantId);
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

				case "coreproductid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreProductId))
							result_where = (d => d.CoreProductId == _CoreProductId);
					}
					else
						result_order = (d => d.CoreProductId);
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

				case "documentno":
					if(is_where)
					{
						result_where = (d => d.DocumentNo.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.DocumentNo);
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

				case "estdeeddate":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _EstDeedDate))
							result_where = (d => d.EstDeedDate == _EstDeedDate);
					}
					else
						result_order = (d => d.EstDeedDate);
					break;

				case "estdeedno":
					if(is_where)
					{
						result_where = (d => d.EstDeedNo.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.EstDeedNo);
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

				case "mvtypeofentity":
					if(is_where)
					{
						result_where = (d => d.MvTypeOfEntity.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvTypeOfEntity);
					break;

				case "name":
					if(is_where)
					{
						result_where = (d => d.Name.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Name);
					break;

				case "notaryname":
					if(is_where)
					{
						result_where = (d => d.NotaryName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.NotaryName);
					break;

				case "participantqty":
					if(is_where)
					{
						if (int.TryParse(search, out var _ParticipantQty))
							result_where = (d => d.ParticipantQty == _ParticipantQty);
					}
					else
						result_order = (d => d.ParticipantQty);
					break;

				case "tin":
					if(is_where)
					{
						result_where = (d => d.Tin.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Tin);
					break;

				case "typeofentityother":
					if(is_where)
					{
						result_where = (d => d.TypeOfEntityOther.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.TypeOfEntityOther);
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

