using System;

namespace AlgorithmDesigner.Models;

public enum StepType
{
    StartEnd,
    Process,
    InputOutput,
    Decision
}

public class AlgorithmStep
{
    public string Id { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public StepType Type { get; set; } = StepType.Process;
}

public class AlgorithmConnection
{
    public string From { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;
    public string? Label { get; set; }
}

public class MermaidDiagram
{
    public MermaidDiagram(string title, string code)
    {
        Title = title;
        Code = code;
        UniqueKey = $"diagram-{Guid.NewGuid():N}";
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public string Title { get; }
    public string Code { get; }
    public string UniqueKey { get; }
    public DateTimeOffset CreatedAt { get; }
}
