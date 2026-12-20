using Enterprise.Shared.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Enterprise.Shared.UnitTests.Database.JsonPropertyExtensionsTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class HasJsonCollectionShould
{
    [Theory]
    [AutoFakeItEasyData]
    public void Serialize_and_track_collection_changes(string value, string anotherValue)
    {
        var options = new DbContextOptionsBuilder<TestContext>()
            .UseNpgsql("Host=localhost;Database=unused;Username=unused;Password=unused")
            .ConfigureWarnings(warnings => warnings.Throw(CoreEventId.AccidentalScalarCollection))
            .Options;
        using var context = new TestContext(options);
        var property = context.Model.FindEntityType(typeof(TestEntity))!.FindProperty(nameof(TestEntity.Values))!;
        var converter = property.GetTypeMapping().Converter!;
        var comparer = property.GetValueComparer()!;
        ICollection<string> values = [value];

        var json = (string)converter.ConvertToProvider(values)!;
        var restored = (ICollection<string>)converter.ConvertFromProvider(json)!;
        var snapshot = (ICollection<string>)comparer.Snapshot(values)!;
        values.Add(anotherValue);

        var primitive = context.Model.FindEntityType(typeof(TestEntity))!.FindProperty(nameof(TestEntity.Tags))!;
        primitive.GetColumnType().ShouldBe("jsonb");
        primitive.GetElementType()!.ClrType.ShouldBe(typeof(string));
        property.GetColumnType().ShouldBe("jsonb");
        restored.ShouldBe([value]);
        comparer.Equals(snapshot, values).ShouldBeFalse();
    }

    private sealed class TestEntity
    {
        public int Id { get; set; }
        public ICollection<string> Values { get; set; } = [];
        public ICollection<string> Tags { get; set; } = [];
    }

    private sealed class TestContext(DbContextOptions<TestContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<TestEntity>().Property(entity => entity.Values).HasJsonCollection();
            builder.Entity<TestEntity>().PrimitiveCollection(entity => entity.Tags).HasColumnType("jsonb");
        }
    }
}
