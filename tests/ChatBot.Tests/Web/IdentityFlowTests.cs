using System.Net;

using ChatBot.Tests.TestSupport;

namespace ChatBot.Tests.Web;

/// <summary>
/// End-to-end tests of the ASP.NET Core Identity pages: real HTTP form posts,
/// real cookies, real password hashing, against an in-memory database.
/// </summary>
public sealed class IdentityFlowTests(TestWebAppFactory factory) : IClassFixture<TestWebAppFactory>
{
    private const string StrongPassword = "Correct-Horse-42";

    private static string NewEmail() => $"user-{Guid.NewGuid():N}@example.com";

    [Fact]
    public async Task Register_confirm_and_log_in()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = factory.CreateBrowserClient();
        var email = NewEmail();

        await client.RegisterAndConfirmAsync(email, StrongPassword, ct);
        var login = await client.LoginAsync(email, StrongPassword, ct);

        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
        var setCookie = string.Join(";", login.Headers.GetValues("Set-Cookie"));
        Assert.Contains("__Host-ChatBot.Auth=", setCookie);
        Assert.Contains("secure", setCookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("httponly", setCookie, StringComparison.OrdinalIgnoreCase);

        // Now logged in: the account page is available instead of redirecting to login.
        var manage = await client.GetAsync("/Account/Manage", ct);
        Assert.Equal(HttpStatusCode.OK, manage.StatusCode);
    }

    [Fact]
    public async Task Unconfirmed_account_cannot_log_in()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = factory.CreateBrowserClient();
        var email = NewEmail();

        await client.SubmitFormAsync("/Account/Register", "register", new()
        {
            ["Input.Email"] = email,
            ["Input.Password"] = StrongPassword,
            ["Input.ConfirmPassword"] = StrongPassword,
        }, ct);
        var login = await client.LoginAsync(email, StrongPassword, ct);

        Assert.Equal(HttpStatusCode.OK, login.StatusCode); // stays on the login page
        Assert.False(login.Headers.TryGetValues("Set-Cookie", out var cookies)
                     && cookies.Any(c => c.StartsWith("__Host-ChatBot.Auth=", StringComparison.Ordinal)));
    }

    [Theory]
    [InlineData("short1A")]           // too short
    [InlineData("alllowercase123")]   // no upper-case letter
    [InlineData("NoDigitsInThisOne")] // no digit
    public async Task Weak_passwords_are_rejected(string weakPassword)
    {
        var ct = TestContext.Current.CancellationToken;
        var client = factory.CreateBrowserClient();

        var response = await client.SubmitFormAsync("/Account/Register", "register", new()
        {
            ["Input.Email"] = NewEmail(),
            ["Input.Password"] = weakPassword,
            ["Input.ConfirmPassword"] = weakPassword,
        }, ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode); // form shown again with errors, no redirect
    }

    [Fact]
    public async Task Five_wrong_passwords_lock_the_account()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = factory.CreateBrowserClient();
        var email = NewEmail();
        await client.RegisterAndConfirmAsync(email, StrongPassword, ct);

        for (var attempt = 1; attempt <= 4; attempt++)
        {
            var wrong = await client.LoginAsync(email, "Wrong-Password-1", ct);
            Assert.Equal(HttpStatusCode.OK, wrong.StatusCode);
        }

        var fifth = await client.LoginAsync(email, "Wrong-Password-1", ct);
        Assert.Contains("Account/Lockout", fifth.Headers.Location?.ToString());

        // Even the right password is refused while locked out.
        var correct = await client.LoginAsync(email, StrongPassword, ct);
        Assert.Contains("Account/Lockout", correct.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Post_without_antiforgery_token_is_rejected()
    {
        var client = factory.CreateBrowserClient();
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["_handler"] = "login",
            ["Input.Email"] = "someone@example.com",
            ["Input.Password"] = StrongPassword,
        });

        var response = await client.PostAsync("/Account/Login", form, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}

/// <summary>Rate limiting gets its own app instance with a low limit.</summary>
public sealed class LoginRateLimitTests(LowRateLimitWebAppFactory factory) : IClassFixture<LowRateLimitWebAppFactory>
{
    [Fact]
    public async Task Too_many_sign_in_posts_get_429_with_retry_advice()
    {
        // All tests in this class share one limit bucket, so count from the first refusal.
        var client = factory.CreateBrowserClient();
        var accepted = 0;
        HttpResponseMessage response;
        while ((response = await client.PostAsync("/Account/Login", new FormUrlEncodedContent([]), TestContext.Current.CancellationToken))
               .StatusCode != HttpStatusCode.TooManyRequests)
        {
            accepted++;
            Assert.True(accepted <= LowRateLimitWebAppFactory.Limit, "The limit was not enforced.");
        }

        Assert.Equal("60", response.Headers.GetValues("Retry-After").Single());
        Assert.Contains("Too many attempts", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Viewing_pages_is_not_limited()
    {
        var client = factory.CreateBrowserClient();

        for (var i = 0; i < LowRateLimitWebAppFactory.Limit + 2; i++)
        {
            var response = await client.GetAsync("/Account/Login", TestContext.Current.CancellationToken);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
