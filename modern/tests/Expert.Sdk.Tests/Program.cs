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
Console.WriteLine("6 SDK checks passed.");

static void Check(bool condition, string name) { if (!condition) throw new Exception(name); }

sealed class Stub(Guid id) : HttpMessageHandler
{
    public bool Answered { get; private set; }
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var path = request.RequestUri!.AbsolutePath;
        var q = new QuestionDto(id, "café", null);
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
