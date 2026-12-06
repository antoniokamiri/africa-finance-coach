using System.Net;

using ChatBot.Tests.TestSupport;

using Microsoft.AspNetCore.Mvc.Testing;

namespace ChatBot.Tests.Web;

/// <summary>
/// Integration tests: start the real web app in memory and send HTTP requests to it.
/// IClassFixture shares one running app between the tests in this class.
/// </summary>
public sealed class WebAppTests(TestWebAppFactory factory) : IClassFixture<TestWebAppFactory>
{
    // Use HTTPS like a real browser (our cookies are HTTPS-only),
    // and don't follow redirects automatically, so tests can check them.
    private readonly HttpClient _client = factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false,
    });

    [Fact]
    public async Task Home_page_loads()
    {
        var response = await _client.GetAsync("/", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("Africa Finance Coach", html);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/Account/Login")]
    public async Task Responses_include_security_headers(string url)
    {
        var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

        Assert.Equal("nosniff", Header(response, "X-Content-Type-Options"));
        Assert.Equal("DENY", Header(response, "X-Frame-Options"));
        Assert.Equal("strict-origin-when-cross-origin", Header(response, "Referrer-Policy"));
        var csp = Header(response, "Content-Security-Policy");
        Assert.Contains("frame-ancestors 'none'", csp);
        Assert.Contains("script-src 'self';", csp);
    }

    [Theory]
    [InlineData("/Account/Login", "Log in")]
    [InlineData("/Account/Register", "Register")]
    [InlineData("/Account/ForgotPassword", "Forgot your password?")]
    public async Task Identity_pages_render_statically_with_antiforgery(string url, string expectedText)
    {
        var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains(expectedText, html);
        Assert.Contains("method=\"post\"", html);
        Assert.Contains("__RequestVerificationToken", html);   // antiforgery hidden field
        Assert.DoesNotContain("MudBlazor.min.css", html.Split("<body")[1]); // no MudBlazor components on these pages
    }

    [Fact]
    public async Task Forms_refuse_plain_http()
    {
        // Secure-only antiforgery cookie: an HTTP (not HTTPS) form page must not be served.
        using var httpClient = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var response = await httpClient.GetAsync("/Account/Login", TestContext.Current.CancellationToken);

        Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Account_manage_requires_login()
    {
        var response = await _client.GetAsync("/Account/Manage", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location?.ToString());
    }

    private static string Header(HttpResponseMessage response, string name) =>
        response.Headers.TryGetValues(name, out var values) ? string.Join(",", values)
        : response.Content.Headers.TryGetValues(name, out var contentValues) ? string.Join(",", contentValues)
        : "";
}
