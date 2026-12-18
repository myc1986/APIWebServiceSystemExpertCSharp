namespace Expert.Sdk;

public sealed record CreateQuestion(string Text);
public sealed record AddAnswer(string Text);
public sealed record QuestionDto(Guid Id, string Text, string? Answer, string State = "pending_human", DateTimeOffset? VerifiedAt = null);
public sealed record HistoryAnswerDto(Guid QuestionId, string Outcome, string? Answer, DateTimeOffset? VerifiedAt);
public sealed record ReviewCandidateDto(Guid Id, string Text, string Candidate, Guid Revision);
public sealed record ReviewDecision(Guid Revision, bool Approve);
