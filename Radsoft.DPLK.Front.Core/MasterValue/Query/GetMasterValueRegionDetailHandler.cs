namespace Radsoft.DPLK.Front.Core.Query;

internal class GetMasterValueRegionDetailHandler : IRequestHandler<GetMasterValueRegionDetailRequest, ObjectResponse<MasterValueRegionDetailResponse>>
{
    private readonly ILogger _Logger;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetMasterValueRegionDetailHandler(
        ILogger<GetMasterValueRegionDetailHandler> logger,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Context = context;
    }

    public async Task<ObjectResponse<MasterValueRegionDetailResponse>> Handle(GetMasterValueRegionDetailRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<MasterValueRegionDetailResponse> result = new();
        try
        {
            var queryResult = await _Context.SingleQuery<MasterValueRegionDetailQueryResult>($"""
                SELECT
                	A.MasterValueId UrbanVillageId,
                	A.CoreMasterValueId UrbanVillageCoreId,
                	A.Code UrbanVillageCode,
                	A.V1 UrbanVillageValue,
                	B.MasterValueId DistrictId,
                	B.CoreMasterValueId DistrictCoreId,
                	B.Code DistrictCode,
                	B.V1 DistrictValue,
                	C.MasterValueId MunicipalId,
                	C.CoreMasterValueId MunicipalCoreId,
                	C.Code MunicipalCode,
                	C.V1 MunicipalValue,
                	D.MasterValueId ProvinceId,
                	D.CoreMasterValueId ProvinceCoreId,
                	D.Code ProvinceCode,
                	D.V1 ProvinceValue
                FROM dbo.MasterValue A
                INNER JOIN dbo.MasterValue B
                	ON B.Type = 'District'
                	AND A.ParentId = B.CoreMasterValueId
                INNER JOIN dbo.MasterValue C
                	ON C.Type = 'Municipal'
                	AND B.ParentId = C.CoreMasterValueId
                INNER JOIN dbo.MasterValue D
                	ON D.Type = 'Province'
                	ANd C.ParentId = D.CoreMasterValueId
                WHERE A.Type = 'UrbanVillage'
                AND A.Code = '{request.UrbanVillageCode}'
                """);

            if (!result.Succeeded)
            {
                result.Error("Something went wrong while execute query", queryResult.Message);
            }

            result.Data = new MasterValueRegionDetailResponse
            {
                Province = new MasterValueReferenceModel(queryResult.Result.ProvinceId, queryResult.Result.ProvinceCoreId, queryResult.Result.ProvinceCode, queryResult.Result.ProvinceValue),
                Municipal = new MasterValueReferenceModel(queryResult.Result.MunicipalId, queryResult.Result.MunicipalCoreId, queryResult.Result.MunicipalCode, queryResult.Result.MunicipalValue),
                District = new MasterValueReferenceModel(queryResult.Result.DistrictId, queryResult.Result.DistrictCoreId, queryResult.Result.DistrictCode, queryResult.Result.DistrictValue),
                UrbanVillage = new MasterValueReferenceModel(queryResult.Result.UrbanVillageId, queryResult.Result.UrbanVillageCoreId, queryResult.Result.UrbanVillageCode, queryResult.Result.UrbanVillageValue)
            };
            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Master Value Region Detail");
            result.Error("Failed Master Value Region Detail", ex.Message);
        }
        return result;
    }
}
