using Microsoft.EntityFrameworkCore;

namespace Pure.Chart.RichRelationalModel.EFCore.Tests;

public sealed class ChartDbContextFixture : IDisposable
{
    public ChartDbContext Context { get; }

    public ChartDbContextFixture()
    {
        DbContextOptions<ChartDbContext> options =
            new DbContextOptionsBuilder<ChartDbContext>()
                .UseInMemoryDatabase(databaseName: nameof(ChartDbContextTests))
                .Options;

        Context = new ChartDbContext(options);
    }

    public void Dispose()
    {
        Context.Dispose();
    }
}
