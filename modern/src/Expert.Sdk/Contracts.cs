namespace Expert.Sdk;

public sealed record CreateQuestion(string Text);
public sealed record AddAnswer(string Text);
public sealed record QuestionDto(Guid Id, string Text, string? Answer);
