using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetParticipantAddressListRequest : ListRequest,IListRequest<GetParticipantAddressListRequest>,IRequest<ListResponse<ParticipantAddressResponse>>
{
}

internal class GetParticipantAddressListHandler : IRequestHandler<GetParticipantAddressListRequest, ListResponse<ParticipantAddressResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantAddressListHandler(
        ILogger<GetParticipantAddressListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<ParticipantAddressResponse>> Handle(GetParticipantAddressListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<ParticipantAddressResponse> result = new ListResponse<ParticipantAddressResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantAddress>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantAddress, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantAddress, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.ParticipantAddressId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<ParticipantAddressResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List ParticipantAddress {request}", request);
            result.Error("Failed Get List ParticipantAddress", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantAddress, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantAddress, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantAddress, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantAddress, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "participantaddressid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _ParticipantAddressId))
							result_where = (d => d.ParticipantAddressId == _ParticipantAddressId);
						else
							result_where = (d => d.ParticipantAddressId == Guid.Empty);
					}
					else
						result_order = (d => d.ParticipantAddressId);
					break;

				case "addressline1":
					if(is_where)
					{
						result_where = (d => d.AddressLine1.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AddressLine1);
					break;

				case "addressline2":
					if(is_where)
					{
						result_where = (d => d.AddressLine2.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AddressLine2);
					break;

				case "addressline3":
					if(is_where)
					{
						result_where = (d => d.AddressLine3.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AddressLine3);
					break;

				case "coreparticipantaddressid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreParticipantAddressId))
							result_where = (d => d.CoreParticipantAddressId == _CoreParticipantAddressId);
					}
					else
						result_order = (d => d.CoreParticipantAddressId);
					break;

				case "coreparticipantid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreParticipantId))
							result_where = (d => d.CoreParticipantId == _CoreParticipantId);
					}
					else
						result_order = (d => d.CoreParticipantId);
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

				case "mvaddresstype":
					if(is_where)
					{
						result_where = (d => d.MvAddressType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvAddressType);
					break;

				case "mvdistrict":
					if(is_where)
					{
						result_where = (d => d.MvDistrict.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvDistrict);
					break;

				case "mvmunicipal":
					if(is_where)
					{
						result_where = (d => d.MvMunicipal.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvMunicipal);
					break;

				case "mvprovince":
					if(is_where)
					{
						result_where = (d => d.MvProvince.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvProvince);
					break;

				case "mvurbanvillage":
					if(is_where)
					{
						result_where = (d => d.MvUrbanVillage.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvUrbanVillage);
					break;

				case "participantid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _ParticipantId))
							result_where = (d => d.ParticipantId == _ParticipantId);
						else
							result_where = (d => d.ParticipantId == Guid.Empty);
					}
					else
						result_order = (d => d.ParticipantId);
					break;

				case "phone":
					if(is_where)
					{
						result_where = (d => d.Phone.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Phone);
					break;

				case "rt":
					if(is_where)
					{
						result_where = (d => d.Rt.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Rt);
					break;

				case "rw":
					if(is_where)
					{
						result_where = (d => d.Rw.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Rw);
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

				case "zipcode":
					if(is_where)
					{
						result_where = (d => d.ZipCode.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.ZipCode);
					break;


            }
        }
        return (result_where, result_order);
    }
    #endregion
}

