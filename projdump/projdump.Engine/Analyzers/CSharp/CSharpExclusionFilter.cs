using projdump.Engine.Core;

namespace projdump.Engine.Analyzers.CSharp;

sealed class CSharpExclusionFilter : IFileExclusionFilter
{
	static readonly HashSet<string> ExcludedFileNames = new(StringComparer.OrdinalIgnoreCase)
	{
		"AssemblyInfo.cs",
		"GlobalUsings.cs",
		"GlobalUsings.g.cs",
	};

	static readonly string[] ExcludedFileSuffixes = [".designer.cs", ".g.cs", ".g.i.cs"];

	static readonly string[] ExcludedPathSegments =
	[
		$"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}",
		$"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}",
		$"{Path.DirectorySeparatorChar}.vs{Path.DirectorySeparatorChar}",
		$"{Path.DirectorySeparatorChar}Migrations{Path.DirectorySeparatorChar}",

		// LibMan and template-vendored client libraries, mostly unminified copies of jQuery and Bootstrap.
		$"{Path.DirectorySeparatorChar}wwwroot{Path.DirectorySeparatorChar}lib{Path.DirectorySeparatorChar}",
	];

	/// <summary>
	/// Determines whether a file is C# build output, generated code or vendored client code.
	/// </summary>
	/// <param name="f">The candidate file gathered from the project tree.</param>
	/// <returns>True when the file should be left out of the report.</returns>
	public bool IsExcluded(FileInfo f) =>
		ExcludedFileNames.Contains(f.Name) ||
		ExcludedPathSegments.Any(seg => f.FullName.Contains(seg, StringComparison.OrdinalIgnoreCase)) ||
		ExcludedFileSuffixes.Any(suffix => f.Name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));
}