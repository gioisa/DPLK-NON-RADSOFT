using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetParticipantListRequest : ListRequest,IListRequest<GetParticipantListRequest>,IRequest<ListResponse<ParticipantResponse>>
{
}

internal class GetParticipantListHandler : IRequestHandler<GetParticipantListRequest, ListResponse<ParticipantResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantListHandler(
        ILogger<GetParticipantListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<ParticipantResponse>> Handle(GetParticipantListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<ParticipantResponse> result = new ListResponse<ParticipantResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.Participant>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.Participant, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.Participant, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.ParticipantId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<ParticipantResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List Participant {request}", request);
            result.Error("Failed Get List Participant", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.Participant, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.Participant, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.Participant, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.Participant, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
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

				case "companyname":
					if(is_where)
					{
						result_where = (d => d.CompanyName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.CompanyName);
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

				case "effectiveworkingdate":
					if(is_where)
					{
						if (DateTime.TryParse(search, out var _EffectiveWorkingDate))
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

				case "mvgender":
					if(is_where)
					{
						result_where = (d => d.MvGender.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvGender);
					break;

				case "mvgrade":
					if(is_where)
					{
						result_where = (d => d.MvGrade.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvGrade);
					break;

				case "mvidcardtype":
					if(is_where)
					{
						result_where = (d => d.MvIdCardType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvIdCardType);
					break;

				case "mvmaritalstatus":
					if(is_where)
					{
						result_where = (d => d.MvMaritalStatus.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvMaritalStatus);
					break;

				case "mvoccupation":
					if(is_where)
					{
						result_where = (d => d.MvOccupation.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvOccupation);
					break;

				case "mvoccupationother":
					if(is_where)
					{
						result_where = (d => d.MvOccupationOther.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvOccupationOther);
					break;

				case "mvoccupationstatus":
					if(is_where)
					{
						result_where = (d => d.MvOccupationStatus.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvOccupationStatus);
					break;

				case "mvoccupationstatusother":
					if(is_where)
					{
						result_where = (d => d.MvOccupationStatusOther.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvOccupationStatusOther);
					break;

				case "mvplaceofbirthprovince":
					if(is_where)
					{
						result_where = (d => d.MvPlaceOfBirthProvince.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvPlaceOfBirthProvince);
					break;

				case "mvposition":
					if(is_where)
					{
						result_where = (d => d.MvPosition.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvPosition);
					break;

				case "mvreligion":
					if(is_where)
					{
						result_where = (d => d.MvReligion.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvReligion);
					break;

				case "name":
					if(is_where)
					{
						result_where = (d => d.Name.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Name);
					break;

				case "namealias":
					if(is_where)
					{
						result_where = (d => d.NameAlias.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.NameAlias);
					break;

				case "participantstatus":
					if(is_where)
					{
						result_where = (d => d.ParticipantStatus.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.ParticipantStatus);
					break;

				case "placeofbirth":
					if(is_where)
					{
						result_where = (d => d.PlaceOfBirth.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.PlaceOfBirth);
					break;

				case "tin":
					if(is_where)
					{
						result_where = (d => d.Tin.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Tin);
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

