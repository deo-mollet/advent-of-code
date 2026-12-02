namespace Jour1;

public static class Part2
{
    public static object Solve()
    {
        string input = Input.Get(1);
        List<string> lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();
        
        var top3 = lines.CountBy(x => Int32.Parse(x))
            .OrderByDescending(p => p.Value)
            .Take(3)
            .ToList();
            

        long produit = top3.Aggregate(1L, (acc, x) => acc * x.Key);
        
        return produit;
    }
}
