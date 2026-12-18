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
Console.WriteLine("11 SDK checks passed.");

static void Check(bool condition, string name) { if (!condition) throw new Exception(name); }

sealed class Stub(Guid id) : HttpMessageHandler
{
    public bool Answered { get; private set; }
    public bool Reviewed { get; private set; }
    private readonly Guid revision = Guid.NewGuid();
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var path = request.RequestUri!.AbsolutePath;
        var q = new QuestionDto(id, "café", null);
        if (path == "/api/v1/ask")
        {
            var body = await request.Content!.ReadFromJsonAsync<CreateQuestion>(cancellationToken: cancellationToken);
            var outcome = body?.Text == "verified"
                ? new HistoryAnswerDto(id, "verified_history", "oui", DateTimeOffset.UtcNow)
                : new HistoryAnswerDto(id, "pending_human", body?.Text == "unverified leak" ? "unverified" : null, null);
            return Reply(HttpStatusCode.OK, outcome);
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
