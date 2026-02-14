using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetBenefitPaymentListRequest : ListRequest,IListRequest<GetBenefitPaymentListRequest>,IRequest<ListResponse<BenefitPaymentResponse>>
{
}

internal class GetBenefitPaymentListHandler : IRequestHandler<GetBenefitPaymentListRequest, ListResponse<BenefitPaymentResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetBenefitPaymentListHandler(
        ILogger<GetBenefitPaymentListHandler> logger,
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

    public async Task<ListResponse<BenefitPaymentResponse>> Handle(GetBenefitPaymentListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<BenefitPaymentResponse> result = new ListResponse<BenefitPaymentResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.BenefitPayment>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.BenefitPayment, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.BenefitPayment, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.BenefitPaymentId);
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
                var mvActuarialParticipantType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.ActuarialParticipantType));
                var mvPensionBenefitType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.PensionBenefitType));

                foreach (var item in data_list)
                {
                    var obj = _Mapper.Map<BenefitPaymentResponse>(item);

                    obj.ActuarialParticipantType = mvActuarialParticipantType.ToReference(item.MvActuarialParticipantType);
                    obj.PensionBenefitType = mvPensionBenefitType.ToReference(item.MvPensionBenefitType);

                    result.List.Add(obj);
                }
            }

			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List BenefitPayment {request}", request);
            result.Error("Failed Get List BenefitPayment", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.BenefitPayment, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.BenefitPayment, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.BenefitPayment, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.BenefitPayment, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "benefitpaymentid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _BenefitPaymentId))
							result_where = (d => d.BenefitPaymentId == _BenefitPaymentId);
						else
							result_where = (d => d.BenefitPaymentId == Guid.Empty);
					}
					else
						result_order = (d => d.BenefitPaymentId);
					break;

				case "addressline":
					if(is_where)
					{
						result_where = (d => d.AddressLine.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AddressLine);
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

				case "district":
					if(is_where)
					{
						result_where = (d => d.District.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.District);
					break;

				case "effectiveworkingdate":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _EffectiveWorkingDate))
							result_where = (d => d.EffectiveWorkingDate == _EffectiveWorkingDate);
					}
					else
						result_order = (d => d.EffectiveWorkingDate);
					break;

				case "email":
					if(is_where)
					{
						result_where = (d => d.Email.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Email);
					break;

				case "employername":
					if(is_where)
					{
						result_where = (d => d.EmployerName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.EmployerName);
					break;

				case "formdate":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _FormDate))
							result_where = (d => d.FormDate == _FormDate);
					}
					else
						result_order = (d => d.FormDate);
					break;

				case "mobilephone":
					if(is_where)
					{
						result_where = (d => d.MobilePhone.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MobilePhone);
					break;

				case "municipal":
					if(is_where)
					{
						result_where = (d => d.Municipal.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Municipal);
					break;

				case "mvactuarialparticipanttype":
					if(is_where)
					{
						result_where = (d => d.MvActuarialParticipantType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvActuarialParticipantType);
					break;

				case "mvpensionbenefittype":
					if(is_where)
					{
						result_where = (d => d.MvPensionBenefitType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvPensionBenefitType);
					break;

				case "name":
					if(is_where)
					{
						result_where = (d => d.Name.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Name);
					break;

				case "participanttype":
					if(is_where)
					{
						result_where = (d => d.ParticipantType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.ParticipantType);
					break;

				case "previousretirementtype":
					if(is_where)
					{
						result_where = (d => d.PreviousRetirementType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.PreviousRetirementType);
					break;

				case "province":
					if(is_where)
					{
						result_where = (d => d.Province.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Province);
					break;

				case "retirementdecreedate":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _RetirementDecreeDate))
							result_where = (d => d.RetirementDecreeDate == _RetirementDecreeDate);
					}
					else
						result_order = (d => d.RetirementDecreeDate);
					break;

				case "retirementdecreenumber":
					if(is_where)
					{
						result_where = (d => d.RetirementDecreeNumber.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.RetirementDecreeNumber);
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

				case "tin":
					if(is_where)
					{
						result_where = (d => d.Tin.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Tin);
					break;

				case "transactiondate":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _TransactionDate))
							result_where = (d => d.TransactionDate == _TransactionDate);
					}
					else
						result_order = (d => d.TransactionDate);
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

				case "urbanvillage":
					if(is_where)
					{
						result_where = (d => d.UrbanVillage.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.UrbanVillage);
					break;

				case "yearsofservice":
					if(is_where)
					{
						if (int.TryParse(search, out var _YearsOfService))
							result_where = (d => d.YearsOfService == _YearsOfService);
					}
					else
						result_order = (d => d.YearsOfService);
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

