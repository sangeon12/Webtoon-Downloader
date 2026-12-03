using System.Net;
using System.Security.Authentication;

namespace Webtoon_Downloader.Sites;

public static class LoginResolver
{
    private static readonly HttpClient Client = new(
        new HttpClientHandler
        {
            AllowAutoRedirect = true,
            MaxAutomaticRedirections = 10,
            SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13
        }
    )
    {
        Timeout = TimeSpan.FromSeconds(15),
        DefaultRequestVersion = HttpVersion.Version11,
        DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact
    };

    public static async Task<bool> RequiresLoginAsync(
        IWebtoonSite site,
        Uri url,
        CancellationToken cancellationToken = default)
    {
        using var response = await Client.GetAsync(
            url,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        string finalUrl = response.RequestMessage?
            .RequestUri?
            .ToString() ?? url.ToString();

        return site.IsLoginPage(finalUrl);
    }
}