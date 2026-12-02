using projdump.Engine.Core.Filters;

namespace projdump.Engine.Tests.Core.Filters;

[TestFixture]
public class LockFileExclusionFilterTests
{
	readonly LockFileExclusionFilter _filter = new();

	[TestCase("bun.lockb")]
	[TestCase("Gemfile.lock")]
	[TestCase("npm-shrinkwrap.json")]
	[TestCase("package-lock.json")]
	[TestCase("packages.lock.json")]
	[TestCase("Podfile.lock")]
	[TestCase("pnpm-lock.yaml")]
	[TestCase("yarn.lock")]
	public void IsExcluded_KnownLockFile_ReturnsTrue(string fileName)
	{
		Assert.That(_filter.IsExcluded(new FileInfo(fileName)), Is.True);
	}

	[TestCase("package.json")]
	[TestCase("appsettings.json")]
	public void IsExcluded_ManifestOrConfigFile_ReturnsFalse(string fileName)
	{
		Assert.That(_filter.IsExcluded(new FileInfo(fileName)), Is.False);
	}
}