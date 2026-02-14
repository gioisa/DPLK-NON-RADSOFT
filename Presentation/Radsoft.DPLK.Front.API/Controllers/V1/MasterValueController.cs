using Microsoft.AspNetCore.Mvc;

namespace Radsoft.DPLK.Front.API.Controllers;

public class MasterValueController : BaseController<MasterValueController>
{
    [HttpGet(template: "get_region_detail/{urbanVillageCode}")]
    public async Task<IActionResult> GetRegionDetail(string urbanVillageCode)
    {
        return Wrapper(await _Mediator.Send(new GetMasterValueRegionDetailRequest
        {
            UrbanVillageCode = urbanVillageCode
        }));
    }

    [HttpGet(template: "reference_list/{type}")]
    public async Task<IActionResult> ReferenceList(MasterValueType type, Guid? id, long? coreId, long? parentId, string code, string search, int? start, int? length)
    {
        var req = new GetMasterValueReferenceListRequest
        {
            Type = type,
            Id = id,
            CoreId = coreId,
            ParentId = parentId,
            Code = code,
            Search = search,
            Start = start,
            Length = length
        };

        return Wrapper(await _Mediator.Send(req), req);
    }
}
