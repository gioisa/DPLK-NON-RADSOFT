using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantMemberListRequest : ListRequest,IListRequest<GetGroupParticipantMemberListRequest>,IRequest<ListResponse<GroupParticipantMemberResponse>>
{
}

internal class GetGroupParticipantMemberListHandler : IRequestHandler<GetGroupParticipantMemberListRequest, ListResponse<GroupParticipantMemberResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantMemberListHandler(
        ILogger<GetGroupParticipantMemberListHandler> logger,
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

    public async Task<ListResponse<GroupParticipantMemberResponse>> Handle(GetGroupParticipantMemberListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<GroupParticipantMemberResponse> result = new ListResponse<GroupParticipantMemberResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantMember>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMember, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMember, bool>>> where = [];
			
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
					query = query.OrderBy(d => d.GroupParticipantMemberId);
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
                var mvGender = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Gender));
                var mvGrade = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Grade));
                var mvPosition = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Position));

                var provinces = data_list.Select(d => d.MvProvince).Distinct().ToList();
                var municipal = data_list.Select(d => d.MvMunicipal).Distinct().ToList();
                var district = data_list.Select(d => d.MvDistrict).Distinct().ToList();
                var village = data_list.Select(d => d.MvUrbanVillage).Distinct().ToList();

                var mvProvince = await _Context.Entity<Data.Model.MasterValue>().Where(d => d.Type == MasterValueType.Province.ToString() && provinces.Contains(d.Code)).AsNoTracking().ToListAsync();
                var mvMunicipal = await _Context.Entity<Data.Model.MasterValue>().Where(d => d.Type == MasterValueType.Municipal.ToString() && municipal.Contains(d.Code)).AsNoTracking().ToListAsync();
                var mvDistrict = await _Context.Entity<Data.Model.MasterValue>().Where(d => d.Type == MasterValueType.District.ToString() && district.Contains(d.Code)).AsNoTracking().ToListAsync();
                var mvVillage = await _Context.Entity<Data.Model.MasterValue>().Where(d => d.Type == MasterValueType.UrbanVillage.ToString() && village.Contains(d.Code)).AsNoTracking().ToListAsync();

                var bankIds = data_list.Select(a => a.CoreBankId).Distinct().ToList();
                var bankBranchIds = data_list.Select(a => a.CoreBankBranchId).Distinct().ToList();

                var banks = await _Context.Entity<Data.Model.Bank>()
                    .Where(a => bankIds.Contains(a.CoreBankId))
                    .Select(a => new
                    {
                        a.CoreBankId,
                        a.Name
                    })
                    .AsNoTracking()
                    .ToListAsync();

                var bankBranchs = await _Context.Entity<Data.Model.BankBranch>()
                    .Where(a => bankBranchIds.Contains(a.CoreBankBranchId))
                    .Select(a => new
                    {
                        a.CoreBankBranchId,
                        a.Name
                    })
                    .AsNoTracking()
                    .ToListAsync();

                foreach (var item in data_list)
                {
                    var obj = _Mapper.Map<GroupParticipantMemberResponse>(item);

                    obj.Gender = mvGender.ToReference(item.MvGender);
                    obj.Grade = mvGrade.ToReference(item.MvGrade);
                    obj.Position = mvPosition.ToReference(item.MvPosition);
                    obj.Province = mvProvince.Where(d => d.Code == item.MvProvince).Select(d => new MasterValueReferenceModel
                    {
                        Id = d.MasterValueId,
                        CoreId = d.CoreMasterValueId,
                        Code = d.Code,
                        Value = d.V1
                    }).FirstOrDefault();
                    obj.Municipal = mvMunicipal.Where(d => d.Code == item.MvMunicipal).Select(d => new MasterValueReferenceModel
                    {
                        Id = d.MasterValueId,
                        CoreId = d.CoreMasterValueId,
                        Code = d.Code,
                        Value = d.V1
                    }).FirstOrDefault();
                    obj.District = mvDistrict.Where(d => d.Code == item.MvDistrict).Select(d => new MasterValueReferenceModel
                    {
                        Id = d.MasterValueId,
                        CoreId = d.CoreMasterValueId,
                        Code = d.Code,
                        Value = d.V1
                    }).FirstOrDefault();
                    obj.UrbanVillage = mvVillage.Where(d => d.Code == item.MvUrbanVillage).Select(d => new MasterValueReferenceModel
                    {
                        Id = d.MasterValueId,
                        CoreId = d.CoreMasterValueId,
                        Code = d.Code,
                        Value = d.V1
                    }).FirstOrDefault();

                    if (item.CoreBankId.HasValue)
                        obj.BankName = banks
                            .Where(a => a.CoreBankId == item.CoreBankId)
                            .Select(a => a.Name)
                            .FirstOrDefault();

                    if (item.CoreBankBranchId.HasValue)
                        obj.BankBranchName = bankBranchs
                            .Where(a => a.CoreBankBranchId == item.CoreBankBranchId)
                            .Select(a => a.Name)
                            .FirstOrDefault();

                    result.List.Add(obj);
                }
            }

			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List GroupParticipantMember {request}", request);
            result.Error("Failed Get List GroupParticipantMember", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMember, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMember, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMember, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMember, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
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

				case "addressline1":
					if(is_where)
					{
						result_where = (d => d.AddressLine1.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AddressLine1);
					break;

				case "bankaccountname":
					if(is_where)
					{
						result_where = (d => d.BankAccountName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.BankAccountName);
					break;

				case "bankaccountnumber":
					if(is_where)
					{
						result_where = (d => d.BankAccountNumber.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.BankAccountNumber);
					break;

				case "corebankid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreBankId))
							result_where = (d => d.CoreBankId == _CoreBankId);
					}
					else
						result_order = (d => d.CoreBankId);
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

				case "coregroupparticipantid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreGroupParticipantId))
							result_where = (d => d.CoreGroupParticipantId == _CoreGroupParticipantId);
					}
					else
						result_order = (d => d.CoreGroupParticipantId);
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

				case "idcardnumber":
					if(is_where)
					{
						result_where = (d => d.IdCardNumber.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.IdCardNumber);
					break;

				case "isterminated":
					if(is_where)
					{
						if (bool.TryParse(search, out var _IsTerminated))
							result_where = (d => d.IsTerminated == _IsTerminated);
					}
					else
						result_order = (d => d.IsTerminated);
					break;

				case "mobilephone":
					if(is_where)
					{
						result_where = (d => d.MobilePhone.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MobilePhone);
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

				case "name":
					if(is_where)
					{
						result_where = (d => d.Name.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Name);
					break;

				case "nip":
					if(is_where)
					{
						result_where = (d => d.Nip.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Nip);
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
						result_where = (d => d.Rt == search);
					}
					else
						result_order = (d => d.Rt);
					break;

				case "rw":
					if(is_where)
					{
						result_where = (d => d.Rw == search);
					}
					else
						result_order = (d => d.Rw);
					break;

				case "status":
					if(is_where)
					{
						result_where = (d => d.Status.Trim().ToLower().Equals(search));
					}
					else
						result_order = (d => d.Status);
					break;

                case "participantstatus":
                    if (is_where)
                    {
                        result_where = (d => d.ParticipantStatus.Trim().ToLower().Equals(search));
                    }
                    else
                        result_order = (d => d.ParticipantStatus);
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

				case "zipcode":
					if(is_where)
					{
						result_where = (d => d.ZipCode.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.ZipCode);
					break;

                case "search":
                    if (is_where)
                    {
                        result_where = (d =>
                                d.Name.Trim().ToLower().Contains(search) ||
                                d.MobilePhone.Trim().ToLower().Contains(search) ||
                                d.Email.Trim().ToLower().Contains(search) ||
                                d.Nip.Trim().ToLower().Contains(search)
                            );
                    }
                    break;
            }
        }
        return (result_where, result_order);
    }
    #endregion
}

