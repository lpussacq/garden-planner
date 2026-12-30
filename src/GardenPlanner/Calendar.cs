namespace GardenPlanner;

public class Calendar
{
    // CA1822 on purpose: it could be static.
    public DateOnly FindHarvest(Plant plant, DateOnly sownOn)
    {
        ArgumentNullException.ThrowIfNull(plant);
        return sownOn.AddDays(plant.DaysToHarvest);
    }

    public static Bed CreateSample()
    {
        var bed = new Bed("Sample", 200);
        // CS0618 on purpose: the obsolete method.
        bed.Add(new Plant("Carrot", 5, 75));
        return bed;
    }

    public static int CountLetters(Bed bed)
    {
        var first = bed?.Plants.FirstOrDefault();
        // CS8602 on purpose: an empty bed has no first plant.
        return first.Name.Length;
    }

#pragma warning disable CA1307 // A silenced warning, on purpose.
    public static bool IsHerb(Plant plant)
    {
        ArgumentNullException.ThrowIfNull(plant);
        return plant.Name.Contains("mint");
    }
#pragma warning restore CA1307
}
