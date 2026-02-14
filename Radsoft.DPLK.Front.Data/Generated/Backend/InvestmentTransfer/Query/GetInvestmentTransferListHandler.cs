using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetInvestmentTransferListRequest : ListRequest,IListRequest<GetInvestmentTransferListRequest>,IRequest<ListResponse<InvestmentTransferResponse>>
{
}

internal class GetInvestmentTransferListHandler : IRequestHandler<GetInvestmentTransferListRequest, ListResponse<InvestmentTransferResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetInvestmentTransferListHandler(
        ILogger<GetInvestmentTransferListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<InvestmentTransferResponse>> Handle(GetInvestmentTransferListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<InvestmentTransferResponse> result = new ListResponse<InvestmentTransferResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.InvestmentTransferId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<InvestmentTransferResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List InvestmentTransfer {request}", request);
            result.Error("Failed Get List InvestmentTransfer", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "investmenttransferid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _InvestmentTransferId))
							result_where = (d => d.InvestmentTransferId == _InvestmentTransferId);
						else
							result_where = (d => d.InvestmentTransferId == Guid.Empty);
					}
					else
						result_order = (d => d.InvestmentTransferId);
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

				case "authorizedofficername1":
					if(is_where)
					{
						result_where = (d => d.AuthorizedOfficerName1.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AuthorizedOfficerName1);
					break;

				case "authorizedofficername2":
					if(is_where)
					{
						result_where = (d => d.AuthorizedOfficerName2.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AuthorizedOfficerName2);
					break;

				case "authorizedofficername3":
					if(is_where)
					{
						result_where = (d => d.AuthorizedOfficerName3.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AuthorizedOfficerName3);
					break;

				case "authorizedofficerposition1":
					if(is_where)
					{
						result_where = (d => d.AuthorizedOfficerPosition1.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AuthorizedOfficerPosition1);
					break;

				case "authorizedofficerposition2":
					if(is_where)
					{
						result_where = (d => d.AuthorizedOfficerPosition2.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AuthorizedOfficerPosition2);
					break;

				case "authorizedofficerposition3":
					if(is_where)
					{
						result_where = (d => d.AuthorizedOfficerPosition3.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AuthorizedOfficerPosition3);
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

				case "formdate":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _FormDate))
							result_where = (d => d.FormDate == _FormDate);
					}
					else
						result_order = (d => d.FormDate);
					break;

				case "idcardnumber":
					if(is_where)
					{
						result_where = (d => d.IdCardNumber.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.IdCardNumber);
					break;

				case "mobilephone":
					if(is_where)
					{
						result_where = (d => d.MobilePhone.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MobilePhone);
					break;

				case "mothersmaidenname":
					if(is_where)
					{
						result_where = (d => d.MothersMaidenName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MothersMaidenName);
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

				case "mvgender":
					if(is_where)
					{
						result_where = (d => d.MvGender.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvGender);
					break;

				case "mvmunicipal":
					if(is_where)
					{
						result_where = (d => d.MvMunicipal.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvMunicipal);
					break;

				case "mvplaceofbirthprovince":
					if(is_where)
					{
						result_where = (d => d.MvPlaceOfBirthProvince.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvPlaceOfBirthProvince);
					break;

				case "mvprovince":
					if(is_where)
					{
						result_where = (d => d.MvProvince.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvProvince);
					break;

				case "mvreligion":
					if(is_where)
					{
						result_where = (d => d.MvReligion.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvReligion);
					break;

				case "mvurbanvillage":
					if(is_where)
					{
						result_where = (d => d.MvUrbanVillage.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvUrbanVillage);
					break;

				case "name":
					if(is_where)
					{
						result_where = (d => d.Name.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Name);
					break;

				case "participantdocumentno":
					if(is_where)
					{
						result_where = (d => d.ParticipantDocumentNo.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.ParticipantDocumentNo);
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

				case "participanttype":
					if(is_where)
					{
						result_where = (d => d.ParticipantType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.ParticipantType);
					break;

				case "paymentdate":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _PaymentDate))
							result_where = (d => d.PaymentDate == _PaymentDate);
					}
					else
						result_order = (d => d.PaymentDate);
					break;

				case "placeofbirth":
					if(is_where)
					{
						result_where = (d => d.PlaceOfBirth.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.PlaceOfBirth);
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

				case "status":
					if(is_where)
					{
						result_where = (d => d.Status.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Status);
					break;

				case "transferfeeamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _TransferFeeAmount))
							result_where = (d => d.TransferFeeAmount == _TransferFeeAmount);
					}
					else
						result_order = (d => d.TransferFeeAmount);
					break;

				case "transfervaluebasetype":
					if(is_where)
					{
						result_where = (d => d.TransferValueBaseType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.TransferValueBaseType);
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

