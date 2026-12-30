using Newtonsoft.Json;

namespace GardenPlanner;

public sealed class Bed(string name, int lengthInCentimeters)
{
    private readonly List<Plant> plants = [];

    public string Name { get; } = name;

    public int LengthInCentimeters { get; } = lengthInCentimeters;

    public IReadOnlyList<Plant> Plants => plants;

    public int UsedLength => plants.Sum(plant => plant.SpacingInCentimeters);

    public bool TryAdd(Plant plant)
    {
        ArgumentNullException.ThrowIfNull(plant);
        if (UsedLength + plant.SpacingInCentimeters > LengthInCentimeters)
        {
            return false;
        }
        plants.Add(plant);
        return true;
    }

    [Obsolete("Use TryAdd, which says whether there was room.")]
    public void Add(Plant plant)
    {
        TryAdd(plant);
    }

    public string Export()
    {
        return JsonConvert.SerializeObject(this);
    }
}
