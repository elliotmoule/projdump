namespace projdump.Engine.Core.Filters;

// Lock files are machine-generated and often the largest file in a repo, whatever the stack.
sealed class LockFileExclusionFilter : IFileExclusionFilter
{
	static readonly HashSet<string> ExcludedFileNames = new(StringComparer.OrdinalIgnoreCase)
	{
		"bun.lock",
		"bun.lockb",
		"Gemfile.lock",
		"npm-shrinkwrap.json",
		"package-lock.json",
		"packages.lock.json",
		"Podfile.lock",
		"pnpm-lock.yaml",
		"yarn.lock",
	};

	/// <summary>
	/// Determines whether a file is a dependency lock file.
	/// </summary>
	/// <param name="f">The candidate file gathered from the project tree.</param>
	/// <returns>True when the file name is a known lock file.</returns>
	public bool IsExcluded(FileInfo f) => ExcludedFileNames.Contains(f.Name);
}