using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;
using PowerOw;

internal static partial class Checks
{
    private static void CheckUpdateBehavior()
    {
        Version installed = new(1, 0, 0, 0);
        byte[] fixture = [3, 1, 4, 1, 5, 9];
        string digest = Convert.ToHexString(SHA256.HashData(fixture)).ToLowerInvariant();
        string url = Updates.Repository + "/releases/download/v1.0.1/" + Updates.InstallerName;
        byte[] Json(string tag = "v1.0.1", string? urlOverride = null, string? digestOverride = null, bool draft = false,
            bool preview = false, long? size = null) => JsonSerializer.SerializeToUtf8Bytes(new
        {
            tag_name = tag, draft, prerelease = preview, body = "## Polski\nNaprawa.\n## English\nFix.",
            assets = new[] { new { name = Updates.InstallerName, size = size ?? fixture.Length,
                browser_download_url = urlOverride ?? url, digest = digestOverride ?? ("sha256:" + digest) } }
        });
        var update = Updates.ParseRelease(Json(), installed)!;
        Require(update.Version == new Version(1, 0, 1, 0), "A newer release is offered");
        Require(Updates.DisplayVersion(installed) == "v1.0" && Updates.DisplayVersion(update.Version) == "v1.0.1", "Version captions");
        Require(Updates.NotesFor(update, "pl") == "Naprawa." && Updates.NotesFor(update, "en") == "Fix."
            && Updates.NotesFor(update, "de") == "Naprawa.", "Localized release note selection");
        var installedNotes = TextCatalog.Codes.Select(Updates.InstalledNotes).ToArray();
        Require(installedNotes.Distinct(StringComparer.Ordinal).Count() == TextCatalog.Codes.Length &&
            installedNotes.All(notes => notes.Length > 20 && !notes.Contains("## ", StringComparison.Ordinal)),
            "The installed completion dialog has a complete notes section for each language");
        foreach (string tag in new[] { "v1.0.0", "v1.0", "v0.9", "v1.0.1-beta", "v01.0.1", "v1.0.1.0" })
            Require(Updates.ParseRelease(Json(tag), installed) is null, $"Ignore tag {tag}");
        Require(Updates.ParseRelease(Json(draft: true), installed) is null &&
            Updates.ParseRelease(Json(preview: true), installed) is null, "Ignore drafts and previews");
        Reject(() => Updates.ParseRelease(Json(urlOverride: url.Replace("github.com/", "example.org/")), installed));
        Reject(() => Updates.ParseRelease(Json(digestOverride: "sha256:" + new string('x', 64)), installed));
        Reject(() => Updates.ParseRelease(Json(size: 0), installed));
        Reject(() => Updates.ParseRelease("""{"tag_name":"v1.0.1","assets":[null]}"""u8, installed));
        Require(!Updates.AllowedRedirect(new Uri("http://release-assets.githubusercontent.com/path")) &&
            !Updates.AllowedRedirect(new Uri("https://release-assets.githubusercontent.com.example.org/path")) &&
            !Updates.AllowedRedirect(new Uri("https://name@release-assets.githubusercontent.com/path")), "Strict HTTPS redirect host");

        var defaults = JsonSerializer.Deserialize<Preferences>("""{"Language":"pl","Theme":0}""")!;
        Require(defaults.AutomaticUpdates && defaults.UpdateIntervalMinutes == 15, "Old preferences retain auto-check defaults");
        DateTimeOffset now = DateTimeOffset.UtcNow;
        Require(UpdateSession.ShouldCheck(true, true, false, false, now, now), "Protection permits a scheduled check in the tray");
        Require(!UpdateSession.ShouldCheck(true, true, false, false, now, now.AddMinutes(15)), "Wait for configured interval");
        Require(!UpdateSession.ShouldCheck(true, false, false, false, now, now), "No tray check while protection is paused");
        Require(UpdateSession.ShouldCheck(true, false, true, false, now, now.AddMinutes(15)), "Check when opened with protection paused");
        Require(!UpdateSession.ShouldCheck(true, false, false, true, now, now.AddMinutes(15)) &&
            UpdateSession.ShouldCheck(true, false, false, true, now, now), "An open window retries at the configured interval after an API limit");
        Require(!UpdateSession.ShouldCheck(false, true, true, true, now, now), "Automatic checking can be turned off");
        byte[] nextRelease = Json("v9.0.0", url.Replace("v1.0.1", "v9.0.0", StringComparison.Ordinal));
        CheckManifestRequests(nextRelease);
        CheckGitHubRequests(nextRelease);
        CheckInvalidManifestAfterClosingWindow();

        string firstFile = Path.Combine(Path.GetTempPath(), "PowerOw-Audit-" + Guid.NewGuid().ToString("N"));
        string wrongFile = firstFile + ".wrong";
        try
        {
            using var client = new HttpClient(new ReleaseResponse(request =>
            {
                Require(request.Headers.CacheControl is null && request.Headers.Pragma.Count == 0,
                    "Versioned installer downloads retain normal caching");
                if (request.RequestUri!.Host == "github.com")
                    return new HttpResponseMessage(HttpStatusCode.Redirect)
                        { Headers = { Location = new Uri("https://release-assets.githubusercontent.com/verified") } };
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(fixture) };
            }));
            var updates = new Updates(client);
            var progress = new AuditProgress();
            updates.Download(update, firstFile, progress, CancellationToken.None).GetAwaiter().GetResult();
            Require(File.ReadAllBytes(firstFile).SequenceEqual(fixture) && progress.Last == 100, "Verified download and 100 percent");
            Reject(() => updates.Download(update with { Sha256 = new string('0', 64) }, wrongFile, progress, CancellationToken.None)
                .GetAwaiter().GetResult());
        }
        finally
        {
            File.Delete(firstFile);
            File.Delete(wrongFile);
        }
        Console.WriteLine("Update checks passed for release metadata, SHA-256, redirected download and protection/interval settings.");

        static void Reject(Action action)
        {
            try { action(); }
            catch (InvalidDataException)
            {
                Require(true, "Invalid update refused");
                return;
            }
            Require(false, "Invalid update was accepted");
        }
    }

    private static void CheckInvalidManifestAfterClosingWindow()
    {
        using var client = new HttpClient(new ReleaseResponse(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""{"tag_name":"v9.0.0","assets":[null]}""")
        }));
        var preferences = new Preferences();
        using var window = new MainForm(new StartupEngine(StartupScope.User, new StateStore(Path.GetTempPath())), preferences);
        using var session = new UpdateSession(window, preferences, new Updates(client), (_, _) => { });
        // A closed owner suppresses the warning dialog so the real update check can run unattended.
        window.Dispose();
        session.CheckNow(window).WaitAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult();
        Require(true, "The manual update check handles invalid release metadata after its owner closes");
    }

    private static void CheckManifestRequests(byte[] release)
    {
        string latest = Updates.Repository + "/releases/latest/download/" + Updates.ManifestName;
        string tagged = Updates.Repository + "/releases/download/v9.0.0/" + Updates.ManifestName;
        string cached = Updates.Repository + "/releases/download/v1.0.7/" + Updates.ManifestName;
        const string asset = "https://release-assets.githubusercontent.com/verified-manifest";
        var addresses = new List<string>();
        using var client = new HttpClient(new ReleaseResponse(request =>
        {
            string address = request.RequestUri!.AbsoluteUri;
            addresses.Add(address);
            Require(request.Headers.Authorization is null, "Release files are fetched without credentials");
            if (address == latest)
            {
                bool revalidate = request.Headers.CacheControl?.NoCache == true &&
                    request.Headers.Pragma.Any(directive => directive.Name == "no-cache");
                return new HttpResponseMessage(HttpStatusCode.Redirect)
                {
                    Headers = { Location = new Uri(new Uri(revalidate ? tagged : cached).AbsolutePath, UriKind.Relative) }
                };
            }
            Require(request.Headers.CacheControl is null && request.Headers.Pragma.Count == 0,
                "Only the mutable release alias requests cache revalidation");
            return address switch
            {
                var value when value == cached => new(HttpStatusCode.OK) { Content = new StringContent("""{"tag_name":"v1.0.7"}""") },
                var value when value == tagged => new(HttpStatusCode.Redirect) { Headers = { Location = new Uri(asset) } },
                asset => new(HttpStatusCode.OK) { Content = new ByteArrayContent(release) },
                _ => throw new InvalidOperationException("Unexpected update endpoint: " + address)
            };
        }));
        var offer = new Updates(client).Check(CancellationToken.None).GetAwaiter().GetResult();
        Require(addresses.SequenceEqual(new[] { latest, tagged, asset }) && offer?.Version == new Version(9, 0, 0, 0),
            "Revalidate a stale release alias and fetch the current public release with no REST request");

        using var rejected = new HttpClient(new ReleaseResponse(request =>
        {
            Require(request.RequestUri?.AbsoluteUri == latest, "Never follow an untrusted manifest redirect");
            return new HttpResponseMessage(HttpStatusCode.Redirect)
                { Headers = { Location = new Uri(tagged.Replace("/PowerOw/", "/OtherRepo/")) } };
        }));
        try
        {
            _ = new Updates(rejected).Check(CancellationToken.None).GetAwaiter().GetResult();
            Require(false, "A manifest redirect to another repository was accepted");
        }
        catch (InvalidDataException)
        {
            Require(true, "Reject a manifest redirect to another repository");
        }
    }

    private static void CheckGitHubRequests(byte[] release)
    {
        var clock = new AuditClock(new DateTimeOffset(2026, 11, 30, 11, 0, 0, TimeSpan.Zero));
        DateTimeOffset deadline = clock.GetUtcNow().AddMinutes(30);
        int requests = 0;
        bool manifestAvailable = false;
        using var client = new HttpClient(new ReleaseResponse(request =>
        {
            if (request.RequestUri?.Host == "github.com")
                return manifestAvailable ? new(HttpStatusCode.OK) { Content = new ByteArrayContent(release) } : new(HttpStatusCode.NotFound);
            Require(request.RequestUri?.AbsoluteUri == "https://api.github.com/repos/proszczok2002/PowerOw/releases/latest",
                "Use the latest public release endpoint");
            Require(request.Headers.Accept.Single().MediaType == "application/vnd.github+json" &&
                request.Headers.GetValues("X-GitHub-Api-Version").Single() == "2026-03-10" &&
                request.Headers.UserAgent.Single().Product?.Name == "PowerOw", "Send the GitHub API media type, version and user agent");
            if (++requests == 1)
            {
                var limited = new HttpResponseMessage(HttpStatusCode.Forbidden);
                limited.Headers.Add("X-RateLimit-Remaining", "0");
                limited.Headers.Add("X-RateLimit-Reset", deadline.ToUnixTimeSeconds().ToString(System.Globalization.CultureInfo.InvariantCulture));
                return limited;
            }
            if (requests == 2)
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(release), Headers = { ETag = new EntityTagHeaderValue("\"release\"") }
                };
            Require(request.Headers.IfNoneMatch.Single().Tag == "\"release\"", "Revalidate unchanged release metadata using ETag");
            return new HttpResponseMessage(HttpStatusCode.NotModified);
        }));
        var updater = new Updates(client, clock);
        Require(Deadline(updater) == deadline, "Honor reset time from the primary limit");
        clock.Advance(TimeSpan.FromMinutes(15));
        Require(Deadline(updater) == deadline && requests == 1, "Repeated checks send no request while limited");
        manifestAvailable = true;
        var restored = updater.Check(CancellationToken.None).GetAwaiter().GetResult();
        Require(restored?.Version == new Version(9, 0, 0, 0) && requests == 1, "Use the restored public manifest before the REST limit resets");
        manifestAvailable = false;
        Require(Deadline(updater) == deadline && requests == 1, "A successful manifest check preserves the REST deadline");
        clock.Advance(TimeSpan.FromMinutes(15));
        var available = updater.Check(CancellationToken.None).GetAwaiter().GetResult();
        Require(available?.Version == new Version(9, 0, 0, 0), "Checking resumes after the GitHub reset");
        Require(updater.Check(CancellationToken.None).GetAwaiter().GetResult() == available, "A 304 retains the verified offer");

        using var retryClient = new HttpClient(WithoutManifest(_ => new HttpResponseMessage(HttpStatusCode.TooManyRequests)
        {
            Headers = { RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(90)) }
        }));
        Require(Deadline(new Updates(retryClient, clock)) == clock.GetUtcNow().AddSeconds(90), "Honor Retry-After on a 429");

        using var secondaryClient = new HttpClient(WithoutManifest(_ => new HttpResponseMessage(HttpStatusCode.Forbidden)
        {
            Content = new StringContent("""{"message":"You have exceeded a secondary rate limit."}""")
        }));
        var secondary = new Updates(secondaryClient, clock);
        Require(Deadline(secondary) == clock.GetUtcNow().AddMinutes(1), "Wait one minute for a secondary limit without headers");
        clock.Advance(TimeSpan.FromMinutes(1));
        Require(Deadline(secondary) == clock.GetUtcNow().AddMinutes(2), "Increase the wait after a repeated secondary limit");

        DateTimeOffset lastRequestReset = clock.GetUtcNow().AddMinutes(18);
        using var lastRequestClient = new HttpClient(WithoutManifest(_ =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(release) };
            response.Headers.Add("X-RateLimit-Remaining", "0");
            response.Headers.Add("X-RateLimit-Reset", lastRequestReset.ToUnixTimeSeconds().ToString(System.Globalization.CultureInfo.InvariantCulture));
            return response;
        }));
        var lastRequest = new Updates(lastRequestClient, clock);
        Require(lastRequest.Check(CancellationToken.None).GetAwaiter().GetResult() == available, "Use the last successful API response");
        Require(Deadline(lastRequest) == lastRequestReset, "Wait for reset before exceeding an exhausted budget");

        using var deniedClient = new HttpClient(WithoutManifest(_ => new HttpResponseMessage(HttpStatusCode.Forbidden)
        {
            Content = new StringContent("""{"message":"Forbidden"}""")
        }));
        try
        {
            _ = new Updates(deniedClient, clock).Check(CancellationToken.None).GetAwaiter().GetResult();
            Require(false, "An ordinary 403 cannot look successful");
        }
        catch (HttpRequestException error)
        {
            Require(error.StatusCode == HttpStatusCode.Forbidden && error is not UpdateRateLimitedException,
                "An ordinary 403 is distinct from the GitHub rate limit");
        }

        static ReleaseResponse WithoutManifest(Func<HttpRequestMessage, HttpResponseMessage> respond) => new(request =>
            request.RequestUri?.Host == "github.com" ? new(HttpStatusCode.NotFound) : respond(request));

        static DateTimeOffset Deadline(Updates updates)
        {
            try { _ = updates.Check(CancellationToken.None).GetAwaiter().GetResult(); }
            catch (UpdateRateLimitedException limit) { return limit.RetryAt; }
            throw new InvalidOperationException("The updater did not report the GitHub rate limit.");
        }
    }

    private sealed class AuditClock(DateTimeOffset now) : TimeProvider
    {
        private DateTimeOffset time = now;
        public override DateTimeOffset GetUtcNow() => time;
        internal void Advance(TimeSpan delta) => time += delta;
    }

    private sealed class ReleaseResponse(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(respond(request));
    }

    private sealed class AuditProgress : IProgress<int>
    {
        internal int Last { get; private set; }
        public void Report(int value) => Last = value;
    }
}
