namespace Jour6;

public static class Part1
{
    public static object Solve()
    {
        string input = Input.Get(6);
        List<string> lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();
        
        var graph = new Dictionary<int, HashSet<int>>();
        
        var pairs = lines.Select(line =>
        {
            var parts = line.Split('-', StringSplitOptions.RemoveEmptyEntries);
            int a = int.Parse(parts[0]);
            List<int> b = parts[1].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
            return (A: a, B: b);
        });
        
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