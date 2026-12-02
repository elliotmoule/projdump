using projdump.Engine.Rendering;

namespace projdump.Engine.Tests.TestSupport;

static class ReportRenderRequestFactory
{
	public static ReportRenderRequest Create(
		DirectoryInfo rootDir,
		IReadOnlyList<FileInfo>? allFiles = null,
		IReadOnlyList<FileInfo>? codeFiles = null,
		IReadOnlyList<FileInfo>? configFiles = null,
		IReadOnlyList<FileInfo>? readmeFiles = null,
		IReadOnlyList<FileInfo>? projFiles = null,
		FileInfo? inputFileInfo = null,
		bool isSolution = false,
		bool slim = false,
		bool excludeTests = false,
		bool excludeScaffoldedModels = false,
		bool searchForReadme = false,
		bool includeStats = false,
		bool includeData = false,
		IReadOnlyList<FileInfo>? dataFiles = null,
		string? scopeDir = null,
		IReadOnlyList<string>? excludeDirs = null) => new()
		{
			ProjectName = "MyApp",
			InputFileInfo = inputFileInfo ?? new FileInfo(Path.Combine(rootDir.FullName, "MyApp.csproj")),
			RootDir = rootDir,
			IsSolution = isSolution,
			Extension = inputFileInfo?.Extension.ToLower() ?? ".csproj",
			Slim = slim,
			ExcludeTests = excludeTests,
			ExcludeScaffoldedModels = excludeScaffoldedModels,
			SearchForReadme = searchForReadme,
			IncludeStats = includeStats,
			IncludeData = includeData,
			ScopeDir = scopeDir,
			ExcludeDirs = excludeDirs ?? [],
			AllFiles = allFiles ?? [],
			CodeFiles = codeFiles ?? [],
			ConfigFiles = configFiles ?? [],
			ScriptFiles = [],
			DataFiles = dataFiles ?? [],
			SqlFiles = [],
			ReadmeFiles = readmeFiles ?? [],
			ProjFiles = projFiles ?? [],
		};
}