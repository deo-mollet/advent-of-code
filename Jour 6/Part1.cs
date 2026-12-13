namespace Jour6;

/// <summary>
/// Jour 6, partie 1. Chaque ligne « a-b,c,d » relie le nœud a aux nœuds b, c et d (graphe non orienté).
/// On retire en boucle les nœuds qui ont 2 voisins ou moins, jusqu'à ce qu'il en reste un.
/// </summary>
public static class Part1
{
    /// <returns>Le premier nœud qui reste après les retraits.</returns>
    public static object Solve()
    {
        string input = Input.Get(6);
        List<string> lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();
        
        // Liste d'adjacence : nœud -> ses voisins.
        var graph = new Dictionary<int, HashSet<int>>();
        
        var pairs = lines.Select(line =>
        {
            var parts = line.Split('-', StringSplitOptions.RemoveEmptyEntries);
            int a = int.Parse(parts[0]);
            List<int> b = parts[1].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
            return (A: a, B: b);
        });
        
        // Chaque lien est ajouté dans les deux sens.
        foreach (var (a, b) in pairs)
        {
            if (!graph.ContainsKey(a)) graph[a] = new HashSet<int>();
            graph[a].UnionWith(b);

            foreach (int i in b)
            {
                if (!graph.ContainsKey(i)) graph[i] = new HashSet<int>();
                graph[i].Add(a);
            }
        }
        // Tous les nœuds faibles d'un tour sont retirés ensemble ; on s'arrête si aucun ne l'est.
        while (graph.Count > 1)
        {
            var aSupprimer = graph
                .Where(kvp => kvp.Value.Count <= 2)
                .Select(kvp => kvp.Key)
                .ToList();
            
            if (aSupprimer.Count == 0) break;

            foreach (int a in aSupprimer)
            {
                foreach (int voisin in graph[a])
                {
                    if (graph.ContainsKey(voisin))
                        graph[voisin].Remove(a);
                }
                graph.Remove(a);
            }
        }
        
        return graph.First().Key;
    }
}