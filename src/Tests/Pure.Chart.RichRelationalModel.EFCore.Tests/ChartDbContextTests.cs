using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Pure.Chart.RichRelationalModel.EFCore.Models;

namespace Pure.Chart.RichRelationalModel.EFCore.Tests;

public sealed class ChartDbContextTests(ChartDbContextFixture fixture)
    : IClassFixture<ChartDbContextFixture>
{
    [Fact]
    public void ChartsDbSetIsNotNull()
    {
        Assert.NotNull(fixture.Context.Charts);
    }

    [Fact]
    public void TypesDbSetIsNotNull()
    {
        Assert.NotNull(fixture.Context.Types);
    }

    [Fact]
    public void AxesDbSetIsNotNull()
    {
        Assert.NotNull(fixture.Context.Axes);
    }

    [Fact]
    public void SeriesDbSetIsNotNull()
    {
        Assert.NotNull(fixture.Context.Series);
    }

    [Fact]
    public void OnModelCreatingRegistersChartEntity()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ChartEFCoreModel)
        );
        Assert.NotNull(entityType);
    }

    [Fact]
    public void OnModelCreatingRegistersChartTypeEntity()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ChartTypeEFCoreModel)
        );
        Assert.NotNull(entityType);
    }

    [Fact]
    public void OnModelCreatingRegistersAxisEntity()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(AxisEFCoreModel)
        );
        Assert.NotNull(entityType);
    }

    [Fact]
    public void OnModelCreatingRegistersSeriesEntity()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ChartSeriesEFCoreModel)
        );
        Assert.NotNull(entityType);
    }

    [Fact]
    public void ChartEntityHasPrimaryKey()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ChartEFCoreModel)
        );
        Assert.NotNull(entityType?.FindPrimaryKey());
    }

    [Fact]
    public void ChartTypeEntityHasPrimaryKey()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ChartTypeEFCoreModel)
        );
        Assert.NotNull(entityType?.FindPrimaryKey());
    }

    [Fact]
    public void AxisEntityHasPrimaryKey()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(AxisEFCoreModel)
        );
        Assert.NotNull(entityType?.FindPrimaryKey());
    }

    [Fact]
    public void SeriesEntityHasPrimaryKey()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ChartSeriesEFCoreModel)
        );
        Assert.NotNull(entityType?.FindPrimaryKey());
    }

    [Fact]
    public void ChartEntityHasForeignKeyToChartType()
    {
        IForeignKey foreignKey = ForeignKey(
            typeof(ChartEFCoreModel),
            nameof(ChartEFCoreModel.TypeId)
        );
        Assert.Equal(
            typeof(ChartTypeEFCoreModel),
            foreignKey.PrincipalEntityType.ClrType
        );
    }

    [Fact]
    public void ChartEntityHasForeignKeyToXAxis()
    {
        IForeignKey foreignKey = ForeignKey(
            typeof(ChartEFCoreModel),
            nameof(ChartEFCoreModel.XAxisId)
        );
        Assert.Equal(typeof(AxisEFCoreModel), foreignKey.PrincipalEntityType.ClrType);
    }

    [Fact]
    public void ChartEntityHasForeignKeyToYAxis()
    {
        IForeignKey foreignKey = ForeignKey(
            typeof(ChartEFCoreModel),
            nameof(ChartEFCoreModel.YAxisId)
        );
        Assert.Equal(typeof(AxisEFCoreModel), foreignKey.PrincipalEntityType.ClrType);
    }

    [Fact]
    public void SeriesEntityHasForeignKeyToChart()
    {
        IForeignKey foreignKey = ForeignKey(
            typeof(ChartSeriesEFCoreModel),
            nameof(ChartSeriesEFCoreModel.ChartId)
        );
        Assert.Equal(typeof(ChartEFCoreModel), foreignKey.PrincipalEntityType.ClrType);
    }

    [Fact]
    public void SeriesEntityForeignKeyToChartCascades()
    {
        IForeignKey foreignKey = ForeignKey(
            typeof(ChartSeriesEFCoreModel),
            nameof(ChartSeriesEFCoreModel.ChartId)
        );
        Assert.Equal(DeleteBehavior.Cascade, foreignKey.DeleteBehavior);
    }

    [Fact]
    public void ChartEntityForeignKeyToChartTypeIsRestrict()
    {
        IForeignKey foreignKey = ForeignKey(
            typeof(ChartEFCoreModel),
            nameof(ChartEFCoreModel.TypeId)
        );
        Assert.Equal(DeleteBehavior.Restrict, foreignKey.DeleteBehavior);
    }

    [Fact]
    public void ChartEntityForeignKeyToXAxisIsRestrict()
    {
        IForeignKey foreignKey = ForeignKey(
            typeof(ChartEFCoreModel),
            nameof(ChartEFCoreModel.XAxisId)
        );
        Assert.Equal(DeleteBehavior.Restrict, foreignKey.DeleteBehavior);
    }

    [Fact]
    public void ChartEntityForeignKeyToYAxisIsRestrict()
    {
        IForeignKey foreignKey = ForeignKey(
            typeof(ChartEFCoreModel),
            nameof(ChartEFCoreModel.YAxisId)
        );
        Assert.Equal(DeleteBehavior.Restrict, foreignKey.DeleteBehavior);
    }

    [Fact]
    public void SeriesEntityHasRequiredColorPropertyWithMaxLengthSeven()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ChartSeriesEFCoreModel)
        );
        IProperty? color = entityType!.FindProperty(nameof(ChartSeriesEFCoreModel.Color));
        Assert.Equal((false, 7), (color!.IsNullable, color.GetMaxLength()));
    }

    [Fact]
    public void AxisEntityHasRequiredLegendPropertyWithMaxLengthSixtyFour()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(AxisEFCoreModel)
        );
        IProperty? legend = entityType!.FindProperty(nameof(AxisEFCoreModel.Legend));
        Assert.Equal((false, 64), (legend!.IsNullable, legend.GetMaxLength()));
    }

    [Fact]
    public void ChartTypeEntityHasUniqueIndexOnName()
    {
        IEntityType? entityType = fixture.Context.Model.FindEntityType(
            typeof(ChartTypeEFCoreModel)
        );
        Assert.Contains(entityType!.GetIndexes(), index =>
            index.IsUnique
            && index.Properties.Single().Name == nameof(ChartTypeEFCoreModel.Name)
        );
    }

    private IForeignKey ForeignKey(Type dependent, string property)
    {
        return fixture
            .Context.Model.FindEntityType(dependent)!
            .GetForeignKeys()
            .Single(fk => fk.Properties.Single().Name == property);
    }
}
