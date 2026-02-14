using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetParticipantInvestmentListRequest : ListRequest,IListRequest<GetParticipantInvestmentListRequest>,IRequest<ListResponse<ParticipantInvestmentResponse>>
{
}

internal class GetParticipantInvestmentListHandler : IRequestHandler<GetParticipantInvestmentListRequest, ListResponse<ParticipantInvestmentResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantInvestmentListHandler(
        ILogger<GetParticipantInvestmentListHandler> logger,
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

    public async Task<ListResponse<ParticipantInvestmentResponse>> Handle(GetParticipantInvestmentListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<ParticipantInvestmentResponse> result = new ListResponse<ParticipantInvestmentResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantInvestment>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantInvestment, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantInvestment, bool>>> where = [];
			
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
					query = query.OrderBy(d => d.ParticipantInvestmentId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

            result.List = [];

            if (data_list != null && data_list.Count > 0)
            {
                var grossIncome = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.GrossIncome));
                var investmentPurpose = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.InvestmentPurpose));
                var premiumPaymentFreq = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.PremiumPaymentFreq));
                var sourceOfFund = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.SourceOfFund));

                foreach (var item in data_list)
                {
                    var obj = _Mapper.Map<ParticipantInvestmentResponse>(item);
                    obj.GrossIncome = grossIncome.ToReference(item.MvGrossIncome);
                    obj.InvestmentPurpose = investmentPurpose.ToReference(item.MvInvestmentPurpose);
                    obj.PremiumPaymentFreq = premiumPaymentFreq.ToReference(item.MvPremiumPaymentFreq);
                    obj.SourceOfFund = sourceOfFund.ToReference(item.MvSourceOfFund);
                    result.List.Add(obj);
                }
            }

			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List ParticipantInvestment {request}", request);
            result.Error("Failed Get List ParticipantInvestment", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantInvestment, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantInvestment, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantInvestment, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantInvestment, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "participantinvestmentid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _ParticipantInvestmentId))
							result_where = (d => d.ParticipantInvestmentId == _ParticipantInvestmentId);
						else
							result_where = (d => d.ParticipantInvestmentId == Guid.Empty);
					}
					else
						result_order = (d => d.ParticipantInvestmentId);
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

				case "investmentpurposeother":
					if(is_where)
					{
						result_where = (d => d.InvestmentPurposeOther.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.InvestmentPurposeOther);
					break;

				case "mvgrossincome":
					if(is_where)
					{
						result_where = (d => d.MvGrossIncome.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvGrossIncome);
					break;

				case "mvinvestmentpurpose":
					if(is_where)
					{
						result_where = (d => d.MvInvestmentPurpose.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvInvestmentPurpose);
					break;

				case "mvpremiumpaymentfreq":
					if(is_where)
					{
						result_where = (d => d.MvPremiumPaymentFreq.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvPremiumPaymentFreq);
					break;

				case "mvsourceoffund":
					if(is_where)
					{
						result_where = (d => d.MvSourceOfFund.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvSourceOfFund);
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

				case "Coreparticipantinvestmentid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreParticipantInvestmentId))
							result_where = (d => d.CoreParticipantInvestmentId == _CoreParticipantInvestmentId);
					}
					else
						result_order = (d => d.CoreParticipantInvestmentId);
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

				case "sourceoffundother":
					if(is_where)
					{
						result_where = (d => d.SourceOfFundOther.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.SourceOfFundOther);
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

