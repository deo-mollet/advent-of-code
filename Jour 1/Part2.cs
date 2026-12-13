namespace Jour1;

/// <summary>
/// Jour 1, partie 2. Comme la partie 1, mais avec les 3 nombres les plus fréquents.
/// </summary>
public static class Part2
{
    /// <returns>Le produit des 3 nombres les plus fréquents.</returns>
    public static object Solve()
    {
        string input = Input.Get(1);
        List<string> lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();
        
        // CountBy donne des paires (nombre, apparitions) ; tri par apparitions décroissantes.
        var top3 = lines.CountBy(x => Int32.Parse(x))
            .OrderByDescending(p => p.Value)
            .Take(3)
            .ToList();
            

        long produit = top3.Aggregate(1L, (acc, x) => acc * x.Key);
        
        return produit;
    }
}
