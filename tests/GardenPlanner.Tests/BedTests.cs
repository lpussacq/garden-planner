using Xunit;

namespace GardenPlanner.Tests;

public sealed class BedTests
{
    private static readonly Plant Carrot = new("Carrot", 5, 75);

    [Fact]
    public void A_bed_takes_plants_until_it_is_full()
    {
        var bed = new Bed("North", 10);

        Assert.True(bed.TryAdd(Carrot));
        Assert.True(bed.TryAdd(Carrot));
        Assert.False(bed.TryAdd(Carrot));
        Assert.Equal(10, bed.UsedLength);
    }

    [Fact]
    public void A_bed_is_exported_with_its_plants()
    {
        var bed = new Bed("South", 100);
        bed.TryAdd(Carrot);

        Assert.Contains("Carrot", bed.Export(), StringComparison.Ordinal);
    }

    [Fact]
    public void The_harvest_comes_after_the_days_of_the_plant()
    {
        Assert.Equal(new DateOnly(2026, 5, 15), new Calendar().FindHarvest(Carrot, new DateOnly(2026, 3, 1)));
    }
}
