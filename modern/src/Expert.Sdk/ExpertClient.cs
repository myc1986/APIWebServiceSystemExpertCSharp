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

    public async Task<HistoryAnswerDto> AskAsync(string text, CancellationToken cancellationToken = default, string? locale = null)
    {
        using var response = await http.PostAsJsonAsync("api/v1/ask", new AskQuestion(text, locale), cancellationToken);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<HistoryAnswerDto>(cancellationToken: cancellationToken)
            ?? throw new InvalidDataException("Missing history result");
        if (result.QuestionId == Guid.Empty) throw new InvalidDataException("Missing source");
        if (result.Outcome == "verified_history")
        {
            if (string.IsNullOrWhiteSpace(result.Answer) || result.VerifiedAt is null || result.Origin != "ai_from_verified_human" || result.SourceRevision is null || result.SourceRevision == Guid.Empty)
                throw new InvalidDataException("Missing verified evidence");
        }
        else if (result.Outcome is "pending_human" or "pending_verification")
        {
            if (result.Answer is not null || result.VerifiedAt is not null)
                throw new InvalidDataException("Unverified answer in history result");
        }
        else throw new InvalidDataException("Unknown history outcome");
        return result;
    }

    public async Task<ReviewCandidateDto?> GetReviewCandidateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await http.GetAsync($"api/v1/questions/{id:D}/review", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ReviewCandidateDto>(cancellationToken: cancellationToken)
            ?? throw new InvalidDataException("Missing review candidate");
    }

    public async Task ReviewAsync(Guid id, Guid revision, bool approve, CancellationToken cancellationToken = default)
    {
        using var response = await http.PostAsJsonAsync($"api/v1/questions/{id:D}/review", new ReviewDecision(revision, approve), cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task<IReadOnlyList<HumanFallbackTaskDto>> ListHumanFallbacksAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/v1/human-fallback", ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<HumanFallbackTaskDto[]>(cancellationToken: ct)
            ?? throw new InvalidDataException("Missing fallback tasks");
    }

    public async Task<HumanFallbackStatusDto?> GetHumanFallbackAsync(Guid requestId, CancellationToken ct = default)
    {
        using var response = await http.GetAsync($"api/v1/human-fallback/{requestId:D}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<HumanFallbackStatusDto>(cancellationToken: ct)
            ?? throw new InvalidDataException("Missing fallback result");
        if (result.RequestId != requestId || result.QuestionId == Guid.Empty)
            throw new InvalidDataException("Missing fallback identity");
        if (result.Outcome == "resolved_human")
        {
            if (string.IsNullOrWhiteSpace(result.Answer) || result.VerifiedAt is null || result.ResolvedAt is null)
                throw new InvalidDataException("Missing human verification evidence");
        }
        else if (result.Outcome != "pending_human" || result.Answer is not null || result.VerifiedAt is not null || result.ResolvedAt is not null)
            throw new InvalidDataException("Unverified human fallback result");
        return result;
    }

    public async Task ResolveHumanFallbackAsync(Guid requestId, Guid revision, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync($"api/v1/human-fallback/{requestId:D}/resolve", new ResolveHumanFallback(revision), ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task<HumanReassessmentDto> RequestHumanReassessmentAsync(Guid questionId, Guid sourceRevision, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync("api/v1/human-reassessment", new RequestHumanReassessment(questionId, sourceRevision), ct);
        response.EnsureSuccessStatusCode();
        return await ReadReassessment(response, ct);
    }
    public async Task<HumanReassessmentDto?> GetHumanReassessmentAsync(Guid id, CancellationToken ct = default)
    {
        using var response = await http.GetAsync($"api/v1/human-reassessment/{id:D}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await ReadReassessment(response, ct);
    }
    public async Task<IReadOnlyList<HumanReassessmentTaskDto>> ListHumanReassessmentsAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/v1/human-reassessment", ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<HumanReassessmentTaskDto[]>(cancellationToken: ct)
            ?? throw new InvalidDataException("Missing review tasks");
    }
    public async Task AnswerHumanReassessmentAsync(Guid id, string text, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync($"api/v1/human-reassessment/{id:D}/answer", new AddAnswer(text), ct);
        response.EnsureSuccessStatusCode();
    }
    public async Task ReviewHumanReassessmentAsync(Guid id, Guid revision, bool approve, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync($"api/v1/human-reassessment/{id:D}/review", new ReviewDecision(revision, approve), ct);
        response.EnsureSuccessStatusCode();
    }
    private static async Task<HumanReassessmentDto> ReadReassessment(HttpResponseMessage response, CancellationToken ct)
    {
        var result = await response.Content.ReadFromJsonAsync<HumanReassessmentDto>(cancellationToken: ct)
            ?? throw new InvalidDataException("Missing human reassessment result");
        if (result.RequestId == Guid.Empty || result.QuestionId == Guid.Empty) throw new InvalidDataException("Missing identity");
        if (result.Outcome == "resolved_human")
        {
            if (string.IsNullOrWhiteSpace(result.Answer) || result.VerifiedAt is null || result.Origin != "verified_human")
                throw new InvalidDataException("Missing human verification");
        }
        else if (result.Outcome is not ("pending_human" or "pending_verification") || result.Answer is not null || result.VerifiedAt is not null || result.Origin is not null)
            throw new InvalidDataException("Unverified answer");
        return result;
    }

    private static async Task<QuestionDto> ReadAsync(HttpResponseMessage response, CancellationToken cancellationToken)
        => await response.Content.ReadFromJsonAsync<QuestionDto>(cancellationToken: cancellationToken)
            ?? throw new InvalidDataException("Missing response");
}
