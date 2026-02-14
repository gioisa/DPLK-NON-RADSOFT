using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Helpers;

#region Base
public interface IBaseHttpRequestHelper
{
    Task<(bool IsSuccess, string ErrorMessage, T Result, Exception ex)> DoRequest<T>(HttpMethod httpMethod, string token, string url, object paramBody, bool isReturnJson = true, bool isContent = true, Dictionary<string, string> additionalHeaders = null) where T : class;
    ObjectResponse<T> Response<T>((bool Status, string Message, ObjectResponse<T> Result, Exception ex) a);
    ListResponse<T> Response<T>((bool Status, string Message, ListResponse<T> Result, Exception ex) a);
    StatusResponse Response((bool Status, string Message, StatusResponse Result, Exception ex) a);
}

public class BaseHttpRequestHelper : IBaseHttpRequestHelper
{
    public async Task<(bool IsSuccess, string ErrorMessage, T Result, Exception ex)> DoRequest<T>(
        HttpMethod httpMethod,
        string token,
        string url,
        object paramBody,
        bool isReturnJson = true,
        bool isContent = true,
        Dictionary<string, string> additionalHeaders = null
    ) where T : class
    {
        try
        {
            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromMinutes(30);
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                if (additionalHeaders != null)
                {
                    foreach (var item in additionalHeaders)
                    {
                        client.DefaultRequestHeaders.Add(item.Key, item.Value);
                    }
                }

                if (!string.IsNullOrEmpty(token))
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var request = new HttpRequestMessage(httpMethod, $"{url}");

                if ((httpMethod == HttpMethod.Post || httpMethod == HttpMethod.Put || httpMethod == HttpMethod.Delete) && paramBody != null)
                {

                    string jsonString = JsonSerializer.Serialize(paramBody);
                    request.Content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                }

                var response = await client.SendAsync(request, HttpCompletionOption.ResponseContentRead);

                var content = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrEmpty(content) && isContent)
                {
                    throw new Exception("Something went wrong, http response Content is null!");
                }

                if (isReturnJson)
                {
                    var result = JsonSerializer.Deserialize<T>(content);
                    return (response.IsSuccessStatusCode, "", result, null);
                }
                else
                {
                    return (response.IsSuccessStatusCode, "", (T)Convert.ChangeType(content, typeof(T)), null);
                }
            }
        }
        catch (Exception ex)
        {
            return (false, ex.Message, null, ex);
        }
    }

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
                result.BadRequest(a.ex.InnerException?.ToString());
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
                result.BadRequest(a.ex.InnerException?.ToString());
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
                result.BadRequest(a.ex.InnerException?.ToString());
            return result;
        }

        return a.Result;
    }
    #endregion
}
#endregion

#region Standard
public interface IHttpRequestHelper
{
    Task<(bool IsSuccess, string ErrorMessage, T Result, Exception ex)> DoRequest<T>(HttpMethod httpMethod, string token, string url, object paramBody) where T : class;
    ObjectResponse<T> Response<T>((bool Status, string Message, ObjectResponse<T> Result, Exception ex) a);
    ListResponse<T> Response<T>((bool Status, string Message, ListResponse<T> Result, Exception ex) a);
    StatusResponse Response((bool Status, string Message, StatusResponse Result, Exception ex) a);
}

public class HttpRequestHelper : BaseHttpRequestHelper, IHttpRequestHelper
{
    public async Task<(bool IsSuccess, string ErrorMessage, T Result, Exception ex)> DoRequest<T>(
       HttpMethod httpMethod,
       string token,
       string url,
       object paramBody
    ) where T : class
    {
        return await base.DoRequest<T>(httpMethod, token, url, paramBody, true, true);
    }
}
#endregion

#region With Token
public interface ITokenHttpRequestHelper
{
    Task<(bool IsSuccess, string ErrorMessage, T Result, Exception ex)> DoRequest<T>(HttpMethod httpMethod, string url, object paramBody) where T : class;
    ObjectResponse<T> Response<T>((bool Status, string Message, ObjectResponse<T> Result, Exception ex) a);
    ListResponse<T> Response<T>((bool Status, string Message, ListResponse<T> Result, Exception ex) a);
    StatusResponse Response((bool Status, string Message, StatusResponse Result, Exception ex) a);
}

public class TokenHttpRequestHelper : BaseHttpRequestHelper, ITokenHttpRequestHelper
{
    private readonly ITokenService _TokenService;

    public TokenHttpRequestHelper(ITokenService tokenService)
    {
        _TokenService = tokenService;
    }

    public async Task<(bool IsSuccess, string ErrorMessage, T Result, Exception ex)> DoRequest<T>(HttpMethod httpMethod, string url, object paramBody) where T : class
    {
        var (BaseUrlAPI, Token) = await _TokenService.GetToken();
        return await base.DoRequest<T>(httpMethod, Token, $"{BaseUrlAPI}{url}", paramBody, true, true);
    }
}
#endregion
