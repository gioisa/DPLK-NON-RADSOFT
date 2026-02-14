using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Radsoft.DPLK.Front.Core.Attributes;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Radsoft.DPLK.Front.Core.Helpers;

public interface ITokenHelper
{
    ObjectResponse<LoggedUserModel> GenerateToken(LoggedUserModel model);
    ObjectResponse<LoggedUserModel> DecodeToken(string token);
}

public class TokenHelper : ITokenHelper
{
    #region Field and Constructor
    private readonly ILogger _Logger;
    private readonly ApplicationConfig _ApplicationConfig;

    public TokenHelper(
        ILogger<TokenHelper> logger,
        IOptions<ApplicationConfig> applicationConfig)
    {
        _Logger = logger;
        _ApplicationConfig = applicationConfig.Value;
    }
    #endregion

    public ObjectResponse<LoggedUserModel> GenerateToken(LoggedUserModel model)
    {
        ObjectResponse<LoggedUserModel> result = new();
        try
        {
            var key = Encoding.UTF8.GetBytes(_ApplicationConfig.SecretKey);

            List<Claim> claims =
            [
                new Claim(JwtRegisteredClaimNames.Jti, $"{model.User.UserAccountId}"),
                new Claim(ClaimTypes.Role, model.User.Role.ToString())
            ];

            DateTime expired = DateTime.UtcNow.AddMinutes(320);

            JwtSecurityToken jwtSecurityToken = new(
                issuer: _ApplicationConfig.Issuer,
                audience: _ApplicationConfig.Audience,
                claims: claims,
                expires: expired,
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            );

            result.Data = model;
            result.Data.RawToken = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            result.Data.ExpiredAt = expired;
            result.OK();
        }
        catch (Exception ex)
        {
            result.Error(ex.Message, ex.InnerException?.Message ?? string.Empty);
        }
        return result;
    }

    public ObjectResponse<LoggedUserModel> DecodeToken(string token)
    {
        ObjectResponse<LoggedUserModel> result = new();
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var identity = handler.ReadJwtToken(token);

            if (identity.Claims != null && identity.Claims.Any())
            {
                var exp = identity.Claims.FirstOrDefault(a => a.Type == "exp")?.Value;
                var ticks = long.Parse(exp);
                
                result.Data = new LoggedUserModel
                {
                    RawToken = token,
                    ExpiredAt = DateTimeOffset.FromUnixTimeSeconds(ticks).ToLocalTime().DateTime,
                    RefreshToken = identity.Claims.FirstOrDefault(a => a.Type == "refresh_token")?.Value,
                    User = new LoggedUserInfoModel
                    {
                        UserAccountId = Guid.Parse(identity.Claims.FirstOrDefault(a => a.Type == JwtRegisteredClaimNames.Jti)?.Value),
                        Role = Enum.Parse<UserRole>(identity.Claims.FirstOrDefault(a => a.Type == ClaimTypes.Role)?.Value)
                    }
                };
                result.OK();
            }
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Decode Token {request}", token);
            result.Error(ex.Message, ex.StackTrace);
        }
        return result;
    }
}
