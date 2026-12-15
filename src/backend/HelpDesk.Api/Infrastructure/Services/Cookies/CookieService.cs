using HelpDesk.Infrastructure.Services.Jwt;

namespace HelpDesk.Infrastructure.Services.Cookies;

public static class CookieService
{
    public static void SetTokenCookies(
        this HttpResponse response,
        TokenResult tokenResult)
    {
        response.Cookies.Append(
            "access_token",
            tokenResult.AccessToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = tokenResult.AccessTokenExpiresAt
            });

        response.SetRefreshTokenCookie(
            tokenResult.RefreshToken,
            tokenResult.RefreshTokenExpiresAt);
    }

    public static void SetRefreshTokenCookie(
        this HttpResponse response,
        string refreshToken,
        DateTimeOffset expiresAt)
    {
        response.Cookies.Append(
            "refresh_token",
            refreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = expiresAt,
                Path = "/api/auth/refresh-token"
            });
    }

    public static void ClearTokenCookies(this HttpResponse response)
    {
        response.Cookies.Delete("access_token");

        response.Cookies.Delete(
            "refresh_token",
            new CookieOptions
            {
                Path = "/api/auth/refresh-token"
            });
    }
}
