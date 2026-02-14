using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Radsoft.DPLK.Front.Core.Helpers;

public interface IHttpRequestHelper
{
    Task<(bool IsSuccess, string ErrorMessage, T Result, Exception Ex)> DoRequest<T>(HttpMethod httpMethod, string token, string url, object paramBody, bool isReturnJson = true, bool isContent = true, Dictionary<string, string> additionalHeaders = null);
    Task<(bool IsSuccess, string ErrorMessage, T Result, Exception ex)> DoRequest<T>(HttpMethod httpMethod, string token, string url, object paramBody);
    ObjectResponse<T> Response<T>((bool Status, string Message, ObjectResponse<T> Result, Exception ex) a);
    ListResponse<T> Response<T>((bool Status, string Message, ListResponse<T> Result, Exception ex) a);
    StatusResponse Response((bool Status, string Message, StatusResponse Result, Exception ex) a);
}

public class HttpRequestHelper : IHttpRequestHelper
{
    private static readonly JsonSerializerOptions _JsonSerializerOptions = new() { PropertyNameCaseInsensitive = true, PropertyNamingPolicy = null };
    private readonly HttpClient _HttpClient;

    public HttpRequestHelper(HttpClient httpClient)
    {
        _HttpClient = httpClient;
    }

    #region Http Request
    public async Task<(bool IsSuccess, string ErrorMessage, T Result, Exception Ex)> DoRequest<T>(HttpMethod httpMethod, string token, string url, object paramBody, bool isReturnJson = true, bool isContent = true, Dictionary<string, string> additionalHeaders = null)
    {
        try
        {
            using var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.CancelAfter(TimeSpan.FromMinutes(30));

            using var httpRequest = new HttpRequestMessage(httpMethod, url);
            httpRequest.Headers.Accept.Clear();

            if (isReturnJson)
                httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            else
                httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*"));

            if (!string.IsNullOrEmpty(token))
                httpRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            if ((httpMethod == HttpMethod.Post || httpMethod == HttpMethod.Put) && paramBody != null)
            {
                string jsonString = JsonSerializer.Serialize(paramBody, _JsonSerializerOptions);
                httpRequest.Content = new StringContent(jsonString, Encoding.UTF8, "application/json");
            }

            if (additionalHeaders != null)
            {
                if (httpRequest.Content is null && additionalHeaders.Keys.Any(a => a.StartsWith("Content-", StringComparison.OrdinalIgnoreCase)))
                    httpRequest.Content = new ByteArrayContent([]);

                foreach (var item in additionalHeaders)
                {
                    if (item.Key.StartsWith("Content-", StringComparison.OrdinalIgnoreCase))
                        httpRequest.Content?.Headers.TryAddWithoutValidation(item.Key, item.Value);
                    else
                        httpRequest.Headers.TryAddWithoutValidation(item.Key, item.Value);
                }
            }

            using var httpResponse = await _HttpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, cancellationTokenSource.Token);

            if (!isContent || httpResponse.StatusCode == System.Net.HttpStatusCode.NoContent || httpMethod == HttpMethod.Head)
            {
                return (httpResponse.IsSuccessStatusCode, "", default, null);
            }

            using var stream = await httpResponse.Content.ReadAsStreamAsync(cancellationTokenSource.Token);

            if (isReturnJson)
            {
                try
                {
                    var mediaType = httpResponse.Content.Headers.ContentType?.MediaType;
                    if (mediaType is not null && !mediaType.Contains("json", StringComparison.OrdinalIgnoreCase))
                        return (false, $"Unexpected content type: {mediaType}", default, null);

                    var result = await JsonSerializer.DeserializeAsync<T>(stream, _JsonSerializerOptions, cancellationTokenSource.Token);
                    return (httpResponse.IsSuccessStatusCode, "", result, null);
                }
                catch (JsonException jex)
                {
                    return (false, "Invalid JSON Payload", default, jex);
                }
            }
            else
            {
                var charset = httpResponse.Content.Headers.ContentType?.CharSet;
                Encoding encoding;

                try
                {
                    encoding = !string.IsNullOrWhiteSpace(charset) ? Encoding.GetEncoding(charset) : Encoding.UTF8;
                }
                catch
                {
                    encoding = Encoding.UTF8;
                }

                using var streamReader = new StreamReader(stream, encoding, true);
                var content = await streamReader.ReadToEndAsync();
                var converter = System.ComponentModel.TypeDescriptor.GetConverter(typeof(T));
                return (httpResponse.IsSuccessStatusCode, "", (T)converter.ConvertFromInvariantString(content), null);
            }
        }
        catch (OperationCanceledException oce)
        {
            return (false, "Request canceled/timeout", default, oce);
        }
        catch (Exception ex)
        {
            return (false, ex.Message, default, ex.InnerException);
        }
    }

    public async Task<(bool IsSuccess, string ErrorMessage, T Result, Exception ex)> DoRequest<T>(
       HttpMethod httpMethod,
       string token,
       string url,
       object paramBody
    )
    {
        return await DoRequest<T>(httpMethod, token, url, paramBody, true, true);
    }
    #endregion

    #region Response
    public ObjectResponse<T> Response<T>((bool Status, string Message, ObjectResponse<T> Result, Exception ex) a)
    {
        var result = new ObjectResponse<T>();
        if (!a.Status)
        {
            if (a.Result != null)
            {
                result.Data = a.Result.Data;
                result.Code = a.Result.Code;
                result.Succeeded = a.Result.Succeeded;
                result.Message = a.Result.Message;
                result.Description = a.Result.Description;
            }
            else
                result.Error(a.Message, a.ex.ToString());
            return result;
        }

        return a.Result;
    }

    public ListResponse<T> Response<T>((bool Status, string Message, ListResponse<T> Result, Exception ex) a)
    {
        var result = new ListResponse<T>();
        if (!a.Status)
        {
            if (a.Result != null)
            {
                result.List = a.Result.List;
                result.Code = a.Result.Code;
                result.Succeeded = a.Result.Succeeded;
                result.Message = a.Result.Message;
                result.Description = a.Result.Description;
            }
            else
                result.Error(a.Message, a.ex.ToString());
            return result;
        }

        return a.Result;
    }

    public StatusResponse Response((bool Status, string Message, StatusResponse Result, Exception ex) a)
    {
        var result = new StatusResponse();
        if (!a.Status)
        {
            if (a.Result != null)
            {
                result.Code = a.Result.Code;
                result.Succeeded = a.Result.Succeeded;
                result.Message = a.Result.Message;
                result.Description = a.Result.Description;
            }
            else
                result.Error(a.Message, a.ex.ToString());
            return result;
        }

        return a.Result;
    }
    #endregion
}
