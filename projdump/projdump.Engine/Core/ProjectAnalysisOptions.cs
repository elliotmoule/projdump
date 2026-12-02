namespace projdump.Engine.Core;

public sealed class ProjectAnalysisOptions
{
	public IReadOnlyList<string> ExcludeDirs { get; init; } = [];

	/// <summary>
	/// Drops scaffolded EF Core contexts and entities. Only the C# analyzer honours it.
	/// </summary>
	public bool ExcludeScaffoldedModels { get; init; }

	public bool ExcludeTests { get; init; }
	public string? ScopeDir { get; init; }
	public bool SearchForReadme { get; init; }
}