namespace AdventOfCode.Aoc2026;

public class Aoc2026Day1
{
    public int Process(List<int> data, bool max = true)
    {
        var inventory = ByggInventory(data);

        var sortert = max
            ? inventory.OrderByDescending(kv => kv.Value).Select(kv => kv.Key).ToList()
            : inventory.OrderBy(kv => kv.Value).Select(kv => kv.Key).ToList();
        var tre = sortert.Take(3).ToList();
        return tre[0] * tre[1] * tre[2];
    }

    private static Inventory ByggInventory(List<int> data)
    {
        var inventory = new Inventory();
        foreach (var id in data)
        {
            inventory.Add(id);
        }

        return inventory;
    }

    public class Inventory : Dictionary<int, int>
    {
        public void Add(int id)
        {
            if (ContainsKey(id))
            {
                this[id]++;
            }
            else
            {
                this[id] = 1;
            }
        }
    }
}