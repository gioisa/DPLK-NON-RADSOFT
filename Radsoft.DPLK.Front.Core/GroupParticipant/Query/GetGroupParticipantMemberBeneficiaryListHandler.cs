using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantMemberBeneficiaryListRequest : ListRequest,IListRequest<GetGroupParticipantMemberBeneficiaryListRequest>,IRequest<ListResponse<GroupParticipantMemberBeneficiaryResponse>>
{
}

internal class GetGroupParticipantMemberBeneficiaryListHandler : IRequestHandler<GetGroupParticipantMemberBeneficiaryListRequest, ListResponse<GroupParticipantMemberBeneficiaryResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantMemberBeneficiaryListHandler(
        ILogger<GetGroupParticipantMemberBeneficiaryListHandler> logger,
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

    public async Task<ListResponse<GroupParticipantMemberBeneficiaryResponse>> Handle(GetGroupParticipantMemberBeneficiaryListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<GroupParticipantMemberBeneficiaryResponse> result = new ListResponse<GroupParticipantMemberBeneficiaryResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberBeneficiary>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberBeneficiary, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberBeneficiary, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.GroupParticipantMemberBeneficiaryId);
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
                var mvBeneficiaryRelation = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.BeneficiaryRelation));

                foreach (var item in data_list)
                {
                    var obj = _Mapper.Map<GroupParticipantMemberBeneficiaryResponse>(item);

                    obj.BeneficiaryRelation = mvBeneficiaryRelation.ToReference(item.MvBeneficiaryRelation);

                    result.List.Add(obj);
                }
            }

			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List GroupParticipantMemberBeneficiary {request}", request);
            result.Error("Failed Get List GroupParticipantMemberBeneficiary", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberBeneficiary, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberBeneficiary, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberBeneficiary, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberBeneficiary, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "groupparticipantmemberbeneficiaryid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _GroupParticipantMemberBeneficiaryId))
							result_where = (d => d.GroupParticipantMemberBeneficiaryId == _GroupParticipantMemberBeneficiaryId);
						else
							result_where = (d => d.GroupParticipantMemberBeneficiaryId == Guid.Empty);
					}
					else
						result_order = (d => d.GroupParticipantMemberBeneficiaryId);
					break;

				case "coregroupparticipantmemberbeneficiaryid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreGroupParticipantMemberBeneficiaryId))
							result_where = (d => d.CoreGroupParticipantMemberBeneficiaryId == _CoreGroupParticipantMemberBeneficiaryId);
					}
					else
						result_order = (d => d.CoreGroupParticipantMemberBeneficiaryId);
					break;

				case "coregroupparticipantmemberid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreGroupParticipantMemberId))
							result_where = (d => d.CoreGroupParticipantMemberId == _CoreGroupParticipantMemberId);
					}
					else
						result_order = (d => d.CoreGroupParticipantMemberId);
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

				case "dateofbirth":
					if(is_where)
					{
						if (DateTime.TryParse(search, out var _DateOfBirth))
							result_where = (d => d.DateOfBirth == _DateOfBirth);
					}
					else
						result_order = (d => d.DateOfBirth);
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

				case "groupparticipantmemberid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _GroupParticipantMemberId))
							result_where = (d => d.GroupParticipantMemberId == _GroupParticipantMemberId);
						else
							result_where = (d => d.GroupParticipantMemberId == Guid.Empty);
					}
					else
						result_order = (d => d.GroupParticipantMemberId);
					break;

				case "idnumber":
					if(is_where)
					{
						result_where = (d => d.IdNumber.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.IdNumber);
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

				case "mvbeneficiaryrelation":
					if(is_where)
					{
						result_where = (d => d.MvBeneficiaryRelation.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvBeneficiaryRelation);
					break;

				case "name":
					if(is_where)
					{
						result_where = (d => d.Name.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Name);
					break;

				case "placeofbirth":
					if(is_where)
					{
						result_where = (d => d.PlaceOfBirth.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.PlaceOfBirth);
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

