using System.Net;
using System.Net.Http.Json;
using Expert.Sdk;

var id = Guid.NewGuid();
using var handler = new Stub(id);
using var http = new HttpClient(handler) { BaseAddress = new Uri("https://example.test/") };
var client = new ExpertClient(http);
Check((await client.CreateAsync("café")).Id == id, "Create and deserialize");
Check((await client.GetAsync(id))?.Text == "café", "Get");
Check(await client.GetAsync(Guid.NewGuid()) is null, "404 mapping");
Check((await client.ListAsync()).Count == 1, "List");
await client.AnswerAsync(id, "oui");
Check(handler.Answered, "Answer payload");
try { await client.ListAsync(0, 101); throw new Exception("Invalid page accepted"); } catch (ArgumentOutOfRangeException) { }
var pending = await client.AskAsync("café");
Check(pending.Outcome == "pending_human" && pending.Answer is null, "Unknown question is queued");
var result = await client.AskAsync("verified");
Check(result.Outcome == "verified_history" && result.Answer == "oui" && result.VerifiedAt is not null, "Verified source");
try { await client.AskAsync("unverified leak"); throw new Exception("Leaked answer accepted"); } catch (InvalidDataException) { }
var candidate = await client.GetReviewCandidateAsync(id);
Check(candidate?.Candidate == "oui", "Reviewer reads candidate");
await client.ReviewAsync(id, candidate!.Revision, true);
Check(handler.Reviewed, "Explicit review revision");
var fallback = await client.AskAsync("budget", locale: "fr");
Check(fallback.HumanRequestId == handler.RequestId && fallback.Answer is null && fallback.Reason == "insufficient_credit", "Budget fallback request");
Check((await client.GetHumanFallbackAsync(handler.RequestId))?.Answer is null, "Pending fallback cannot leak");
var task = (await client.ListHumanFallbacksAsync()).Single();
await client.ResolveHumanFallbackAsync(task.RequestId, task.VerifiedRevision);
Check((await client.GetHumanFallbackAsync(task.RequestId))?.Outcome == "resolved_human", "Manual fallback resolved");
Console.WriteLine("14 SDK checks passed.");

static void Check(bool condition, string name) { if (!condition) throw new Exception(name); }

sealed class Stub(Guid id) : HttpMessageHandler
{
    public bool Answered { get; private set; }
    public bool Reviewed { get; private set; }
    public Guid RequestId { get; } = Guid.NewGuid();
    public bool Resolved { get; private set; }
    private readonly Guid revision = Guid.NewGuid();
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var path = request.RequestUri!.AbsolutePath;
        var q = new QuestionDto(id, "café", null);
        if (path == "/api/v1/ask")
        {
            var body = await request.Content!.ReadFromJsonAsync<AskQuestion>(cancellationToken: cancellationToken);
            var outcome = body?.Text == "verified"
                ? new HistoryAnswerDto(id, "verified_history", "oui", DateTimeOffset.UtcNow, Origin: "ai_from_verified_human", SourceRevision: revision)
                : new HistoryAnswerDto(id, "pending_human", body?.Text == "unverified leak" ? "unverified" : null, null, RequestId, body?.Text == "budget" ? "insufficient_credit" : "no_verified_source");
            return Reply(HttpStatusCode.OK, outcome);
        }
        if (path == "/api/v1/human-fallback") return Reply(HttpStatusCode.OK, new[] { new HumanFallbackTaskDto(RequestId, id, "café", "insufficient_credit", "oui", revision, DateTimeOffset.UtcNow) });
        if (path == $"/api/v1/human-fallback/{RequestId:D}")
            return Reply(HttpStatusCode.OK, new HumanFallbackStatusDto(RequestId, id, Resolved ? "resolved_human" : "pending_human",
                Resolved ? "oui" : null, Resolved ? DateTimeOffset.UtcNow : null, Resolved ? DateTimeOffset.UtcNow : null));
        if (path == $"/api/v1/human-fallback/{RequestId:D}/resolve")
        {
            var body = await request.Content!.ReadFromJsonAsync<ResolveHumanFallback>(cancellationToken: cancellationToken);
            Resolved = body?.Revision == revision;
            return new HttpResponseMessage(Resolved ? HttpStatusCode.NoContent : HttpStatusCode.BadRequest);
        }
        if (path == $"/api/v1/questions/{id:D}/review")
        {
            if (request.Method == HttpMethod.Get) return Reply(HttpStatusCode.OK, new ReviewCandidateDto(id, "café", "oui", revision));
            var body = await request.Content!.ReadFromJsonAsync<ReviewDecision>(cancellationToken: cancellationToken);
            Reviewed = body?.Revision == revision && body.Approve;
            return new HttpResponseMessage(Reviewed ? HttpStatusCode.NoContent : HttpStatusCode.BadRequest);
        }
        if (path == "/api/v1/questions" && request.Method == HttpMethod.Post)
        {
            var body = await request.Content!.ReadFromJsonAsync<CreateQuestion>(cancellationToken: cancellationToken);
            return Reply(body?.Text == "café" ? HttpStatusCode.Created : HttpStatusCode.BadRequest, q);
        }
        if (path == "/api/v1/questions") return Reply(HttpStatusCode.OK, new[] { q });
        if (path == $"/api/v1/questions/{id:D}/answer")
        {
            Answered = (await request.Content!.ReadFromJsonAsync<AddAnswer>(cancellationToken: cancellationToken))?.Text == "oui";
            return new HttpResponseMessage(Answered ? HttpStatusCode.NoContent : HttpStatusCode.BadRequest);
        }
        return path == $"/api/v1/questions/{id:D}" ? Reply(HttpStatusCode.OK, q) : new HttpResponseMessage(HttpStatusCode.NotFound);
    }
    private static HttpResponseMessage Reply<T>(HttpStatusCode status, T body) => new(status) { Content = JsonContent.Create(body) };
}
