using projdump.Engine.Analyzers.CSharp;
using projdump.Engine.Tests.TestSupport;

namespace projdump.Engine.Tests.Analyzers.CSharp;

[TestFixture]
[Category("Integration")]
public class ScaffoldedEfModelLocatorIntegrationTests
{
	const string ScaffoldedContext = """
		public partial class ShopContext : DbContext
		{
			public virtual DbSet<Customer> Customers { get; set; }
			public virtual DbSet<Shop.Models.Order> Orders { get; set; }

			protected override void OnModelCreating(ModelBuilder modelBuilder)
			{
				OnModelCreatingPartial(modelBuilder);
			}

			partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
		}
		""";

	const string ContextCustomisation = """
		public partial class ShopContext
		{
			partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
			{
				modelBuilder.Entity<Order>().HasQueryFilter(order => !order.IsDeleted);
			}
		}
		""";

	static List<FileInfo> GatherCsFiles(TempProjectDirectory temp) =>
		[.. temp.RootDirectoryInfo.GetFiles("*.cs", SearchOption.AllDirectories)];

	static void WriteScaffoldedProject(TempProjectDirectory temp)
	{
		temp.WriteFile(Path.Combine("Data", "ShopContext.cs"), ScaffoldedContext);
		temp.WriteFile(Path.Combine("Models", "Customer.cs"), "public partial class Customer { }");
		temp.WriteFile(Path.Combine("Models", "Order.cs"), "public partial class Order { }");
		temp.WriteFile(Path.Combine("Services", "OrderService.cs"), "public class OrderService { }");
	}

	[Test]
	public void Locate_HandWrittenContextPartial_IsNotReturned()
	{
		using var temp = new TempProjectDirectory();
		WriteScaffoldedProject(temp);
		string customisationPath = temp.WriteFile(Path.Combine("Data", "ShopContext.Custom.cs"), ContextCustomisation);

		var scaffolded = ScaffoldedEfModelLocator.Locate(GatherCsFiles(temp));

		Assert.That(scaffolded, Does.Not.Contain(customisationPath));
	}

	[Test]
	public void Locate_NoScaffoldedContext_ReturnsEmpty()
	{
		using var temp = new TempProjectDirectory();
		temp.WriteFile(Path.Combine("Models", "Order.cs"), "public class Order { }");

		Assert.That(ScaffoldedEfModelLocator.Locate(GatherCsFiles(temp)), Is.Empty);
	}

	[Test]
	public void Locate_SameNamedPartialOutsideOutputFolder_IsNotReturned()
	{
		using var temp = new TempProjectDirectory();
		WriteScaffoldedProject(temp);
		string partialPath = temp.WriteFile(Path.Combine("Partials", "Order.cs"), "public partial class Order { public bool IsOverdue => false; }");

		var scaffolded = ScaffoldedEfModelLocator.Locate(GatherCsFiles(temp));

		Assert.That(scaffolded, Does.Not.Contain(partialPath));
	}

	[Test]
	public void Locate_ScaffoldedContext_ReturnsContextAndEntityFiles()
	{
		using var temp = new TempProjectDirectory();
		WriteScaffoldedProject(temp);

		var scaffolded = ScaffoldedEfModelLocator.Locate(GatherCsFiles(temp));

		Assert.That(scaffolded, Is.EquivalentTo(new[]
		{
			temp.GetFullPath(Path.Combine("Data", "ShopContext.cs")),
			temp.GetFullPath(Path.Combine("Models", "Customer.cs")),
			temp.GetFullPath(Path.Combine("Models", "Order.cs")),
		}));
	}
}