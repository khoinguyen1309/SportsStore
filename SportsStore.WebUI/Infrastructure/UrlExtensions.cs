// SportsStore.WebUI/Infrastructure/UrlExtensions.cs
namespace SportsStore.WebUI.Infrastructure;

public static class UrlExtensions
{
    public static string PathAndQuery(this HttpRequest request)
    {
        return $"{request.Path}{request.QueryString}";
    }
}