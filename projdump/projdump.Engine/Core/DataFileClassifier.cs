namespace projdump.Engine.Core;

// Like ScriptFileClassifier: a CSV means the same thing in every stack. Analyzers still
// drop their own configuration files, since those rules differ per stack.
static class DataFileClassifier
{
	static readonly HashSet<string> DataExtensions = new(StringComparer.OrdinalIgnoreCase) { ".csv", ".json", ".jsonl", ".ndjson", ".tsv" };

	// JSON manifests that describe tooling rather than hold data.
	static readonly HashSet<string> ToolingJsonFileNames = new(StringComparer.OrdinalIgnoreCase)
	{
		".eslintrc.json",
		".prettierrc.json",
		"bundleconfig.json",
		"dotnet-tools.json",
		"global.json",
		"jsconfig.json",
		"launchSettings.json",
		"libman.json",
		"package.json",
	};

	/// <summary>
	/// Determines whether a file holds data, such as fixtures, seed rows or exports.
	/// </summary>
	/// <param name="f">The file being classified.</param>
	/// <returns>True for csv, tsv, jsonl, ndjson and JSON that isn't a known tooling manifest.</returns>
	public static bool IsDataFile(FileInfo f) =>
		DataExtensions.Contains(f.Extension) &&
		!ToolingJsonFileNames.Contains(f.Name) &&
		!f.Name.StartsWith("tsconfig.", StringComparison.OrdinalIgnoreCase);
}