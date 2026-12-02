using projdump.Engine.Core;
using projdump.Engine.Tests.TestSupport;

namespace projdump.Engine.Tests.Core;

[TestFixture]
public class DataFileClassifierTests
{
	static FileInfo FixtureFile(string fileName) => new(FakePaths.Combine("MyApp", fileName));

	[TestCase("orders.csv")]
	[TestCase("rates.tsv")]
	[TestCase("events.jsonl")]
	[TestCase("events.ndjson")]
	[TestCase("products.json")]
	[TestCase("PRODUCTS.CSV")]
	public void IsDataFile_DataExtension_ReturnsTrue(string fileName)
	{
		Assert.That(DataFileClassifier.IsDataFile(FixtureFile(fileName)), Is.True);
	}

	[TestCase("schema.sql")]
	[TestCase("layout.xml")]
	[TestCase("Program.cs")]
	public void IsDataFile_NonDataExtension_ReturnsFalse(string fileName)
	{
		Assert.That(DataFileClassifier.IsDataFile(FixtureFile(fileName)), Is.False);
	}

	[TestCase("package.json")]
	[TestCase("tsconfig.json")]
	[TestCase("tsconfig.app.json")]
	[TestCase("global.json")]
	[TestCase("launchSettings.json")]
	public void IsDataFile_ToolingJsonManifest_ReturnsFalse(string fileName)
	{
		Assert.That(DataFileClassifier.IsDataFile(FixtureFile(fileName)), Is.False);
	}
}