using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantInvestmentListRequest : ListRequest,IListRequest<GetGroupParticipantInvestmentListRequest>,IRequest<ListResponse<GroupParticipantInvestmentResponse>>
{
}

internal class GetGroupParticipantInvestmentListHandler : IRequestHandler<GetGroupParticipantInvestmentListRequest, ListResponse<GroupParticipantInvestmentResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantInvestmentListHandler(
        ILogger<GetGroupParticipantInvestmentListHandler> logger,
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

    public async Task<ListResponse<GroupParticipantInvestmentResponse>> Handle(GetGroupParticipantInvestmentListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<GroupParticipantInvestmentResponse> result = new ListResponse<GroupParticipantInvestmentResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantInvestment>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantInvestment, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantInvestment, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.GroupParticipantInvestmentId);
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
                var mvPremiumType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.PremiumType));
                var mvPremiumPaymentFreq = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.PremiumPaymentFreq));

                foreach (var item in data_list)
                {
                    var obj = _Mapper.Map<GroupParticipantInvestmentResponse>(item);

                    obj.EmployerPremiumType = mvPremiumType.ToReference(item.MvEmployerPremiumType);
                    obj.PremiumType = mvPremiumType.ToReference(item.MvPremiumType);
                    obj.PremiumPaymentFreq = mvPremiumPaymentFreq.ToReference(item.MvPremiumPaymentFreq);

                    result.List.Add(obj);
                }
            }

			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List GroupParticipantInvestment {request}", request);
            result.Error("Failed Get List GroupParticipantInvestment", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantInvestment, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantInvestment, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantInvestment, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantInvestment, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "groupparticipantinvestmentid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _GroupParticipantInvestmentId))
							result_where = (d => d.GroupParticipantInvestmentId == _GroupParticipantInvestmentId);
						else
							result_where = (d => d.GroupParticipantInvestmentId == Guid.Empty);
					}
					else
						result_order = (d => d.GroupParticipantInvestmentId);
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

				case "coregroupparticipantinvestmentid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreGroupParticipantInvestmentId))
							result_where = (d => d.CoreGroupParticipantInvestmentId == _CoreGroupParticipantInvestmentId);
					}
					else
						result_order = (d => d.CoreGroupParticipantInvestmentId);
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

				case "employerpremium":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _EmployerPremium))
							result_where = (d => d.EmployerPremium == _EmployerPremium);
					}
					else
						result_order = (d => d.EmployerPremium);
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

				case "mvemployerpremiumtype":
					if(is_where)
					{
						result_where = (d => d.MvEmployerPremiumType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvEmployerPremiumType);
					break;

				case "mvpremiumpaymentfreq":
					if(is_where)
					{
						result_where = (d => d.MvPremiumPaymentFreq.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvPremiumPaymentFreq);
					break;

				case "mvpremiumtype":
					if(is_where)
					{
						result_where = (d => d.MvPremiumType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvPremiumType);
					break;

				case "pensionage":
					if(is_where)
					{
						if (int.TryParse(search, out var _PensionAge))
							result_where = (d => d.PensionAge == _PensionAge);
					}
					else
						result_order = (d => d.PensionAge);
					break;

				case "premium":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _Premium))
							result_where = (d => d.Premium == _Premium);
					}
					else
						result_order = (d => d.Premium);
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

