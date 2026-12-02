using projdump.Engine.Analyzers.CSharp;
using projdump.Engine.Tests.TestSupport;

namespace projdump.Engine.Tests.Analyzers.CSharp;

[TestFixture]
public class CSharpExclusionFilterTests
{
	readonly CSharpExclusionFilter _filter = new();

	static FileInfo FixtureFile(params string[] segments) => new(FakePaths.Combine(segments));

	[TestCase("AssemblyInfo.cs")]
	[TestCase("GlobalUsings.cs")]
	[TestCase("GlobalUsings.g.cs")]
	public void IsExcluded_BoilerplateFileName_ReturnsTrue(string fileName)
	{
		Assert.That(_filter.IsExcluded(FixtureFile("MyApp", fileName)), Is.True);
	}

	[TestCase("bin")]
	[TestCase("obj")]
	[TestCase(".vs")]
	[TestCase("Migrations")]
	public void IsExcluded_BuildOrToolingFolder_ReturnsTrue(string folder)
	{
		Assert.That(_filter.IsExcluded(FixtureFile("MyApp", folder, "Debug", "Thing.cs")), Is.True);
	}

	[TestCase("Bin")]
	[TestCase("OBJ")]
	[TestCase("migrations")]
	public void IsExcluded_BuildOrToolingFolderInDifferentCase_ReturnsTrue(string folder)
	{
		Assert.That(_filter.IsExcluded(FixtureFile("MyApp", folder, "Debug", "Thing.cs")), Is.True);
	}

	[TestCase("MainWindow.designer.cs")]
	[TestCase("Reference.g.cs")]
	[TestCase("Reference.g.i.cs")]
	public void IsExcluded_GeneratedFileSuffix_ReturnsTrue(string fileName)
	{
		Assert.That(_filter.IsExcluded(FixtureFile("MyApp", fileName)), Is.True);
	}

	[Test]
	public void IsExcluded_HandWrittenWwwrootScript_ReturnsFalse()
	{
		Assert.That(_filter.IsExcluded(FixtureFile("MyApp", "wwwroot", "js", "site.js")), Is.False);
	}

	[Test]
	public void IsExcluded_RegularSourceFile_ReturnsFalse()
	{
		Assert.That(_filter.IsExcluded(FixtureFile("MyApp", "src", "OrderService.cs")), Is.False);
	}

	[Test]
	public void IsExcluded_WwwrootLibFolder_ReturnsTrue()
	{
		Assert.That(_filter.IsExcluded(FixtureFile("MyApp", "wwwroot", "lib", "jquery", "dist", "jquery.js")), Is.True);
	}
}