namespace Expert.Sdk;

public sealed record CreateQuestion(string Text);
public sealed record AskQuestion(string Text, string? Locale = null);
public sealed record AddAnswer(string Text);
public sealed record QuestionDto(Guid Id, string Text, string? Answer, string State = "pending_human", DateTimeOffset? VerifiedAt = null);
public sealed record HistoryAnswerDto(Guid QuestionId, string Outcome, string? Answer, DateTimeOffset? VerifiedAt, Guid? HumanRequestId = null, string? Reason = null, string? Origin = null, Guid? SourceRevision = null);
public sealed record ReviewCandidateDto(Guid Id, string Text, string Candidate, Guid Revision);
public sealed record ReviewDecision(Guid Revision, bool Approve);
public sealed record HumanFallbackTaskDto(Guid RequestId, Guid QuestionId, string Question, string Reason,
    string VerifiedAnswer, Guid VerifiedRevision, DateTimeOffset VerifiedAt);
public sealed record HumanFallbackStatusDto(Guid RequestId, Guid QuestionId, string Outcome, string? Answer, DateTimeOffset? VerifiedAt, DateTimeOffset? ResolvedAt);
public sealed record ResolveHumanFallback(Guid Revision);

public sealed record RequestHumanReassessment(Guid QuestionId, Guid SourceRevision);
public sealed record HumanReassessmentDto(Guid RequestId, Guid QuestionId, string Question, string Outcome,
    string? Answer, DateTimeOffset? VerifiedAt, string? Origin);
public sealed record HumanReassessmentTaskDto(Guid RequestId, Guid QuestionId, string Question, string State,
    string? Candidate, Guid? Revision);
