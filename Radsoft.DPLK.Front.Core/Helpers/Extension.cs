using Hangfire;

namespace Radsoft.DPLK.Front.Core.Helpers;

public static class MediatorExtension
{
    public static void Enqueue(this IMediator mediator, string jobName, IBaseRequest request, CancellationToken cancellationToken = default)
    {
        var client = new BackgroundJobClient();
        client.Enqueue<MediatorHangfireBridge>(_ => _.Send(jobName, request, cancellationToken));
    }
}

public static class MasterValueExtension
{
    public static MasterValueReferenceModel ToReference(this ListResponse<MasterValueReferenceResponse> dataList, string code)
    {
        if (!dataList.Succeeded)
            return null;

        if (string.IsNullOrEmpty(code))
            return null;

        return dataList.List
            .Where(a => a.Code == code)
            .Select(a => new MasterValueReferenceModel
            {
                Id = a.Id,
                CoreId = a.CoreId,
                Code = a.Code,
                Value = a.Value
            })
            .FirstOrDefault();
    }
}

public static class TimeZone
{
    public static TimeZoneInfo GetWIB()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
        }
        catch
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("Asia/Jakarta");
            }
            catch
            {
                return TimeZoneInfo.CreateCustomTimeZone("WIB", TimeSpan.FromHours(7), "WIB", "WIB");
            }
        }
    }
}