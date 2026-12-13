namespace Jour1;

/// <summary>
/// Jour 1, partie 1. L'entrée est une liste de nombres, un par ligne.
/// On compte les apparitions de chaque nombre et on garde les 3 nombres les moins fréquents.
/// </summary>
public static class Part1
{
    /// <returns>Le produit des 3 nombres les moins fréquents.</returns>
    public static object Solve()
    {
        string input = Input.Get(1);
        List<string> lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();
        
        // CountBy donne des paires (nombre, apparitions) ; tri par apparitions croissantes.
        var top3 = lines.CountBy(x => Int32.Parse(x))
            .OrderBy(p => p.Value)
            .Take(3)
            .ToList();
            

        // long : le produit peut dépasser la capacité d'un int.
        long produit = top3.Aggregate(1L, (acc, x) => acc * x.Key);
        
        return produit;
    }
}

