using System.Net;
using System.Net.Http.Json;

namespace Expert.Sdk;

public sealed class ExpertClient(HttpClient http)
{
    public async Task<QuestionDto?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await http.GetAsync($"api/v1/questions/{id:D}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await ReadAsync(response, cancellationToken);
    }

    public async Task<IReadOnlyList<QuestionDto>> ListAsync(int offset = 0, int limit = 50, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        if (limit is < 1 or > 100) throw new ArgumentOutOfRangeException(nameof(limit));
        using var response = await http.GetAsync(FormattableString.Invariant($"api/v1/questions?offset={offset}&limit={limit}"), cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<QuestionDto[]>(cancellationToken: cancellationToken)
            ?? throw new InvalidDataException("Missing response");
    }

    public async Task<QuestionDto> CreateAsync(string text, CancellationToken cancellationToken = default)
    {
        using var response = await http.PostAsJsonAsync("api/v1/questions", new CreateQuestion(text), cancellationToken);
        response.EnsureSuccessStatusCode();
        return await ReadAsync(response, cancellationToken);
    }

    public async Task AnswerAsync(Guid id, string text, CancellationToken cancellationToken = default)
    {
        using var response = await http.PostAsJsonAsync($"api/v1/questions/{id:D}/answer", new AddAnswer(text), cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private static async Task<QuestionDto> ReadAsync(HttpResponseMessage response, CancellationToken cancellationToken)
        => await response.Content.ReadFromJsonAsync<QuestionDto>(cancellationToken: cancellationToken)
            ?? throw new InvalidDataException("Missing response");
}
