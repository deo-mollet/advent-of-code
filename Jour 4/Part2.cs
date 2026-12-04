namespace Jour4;

public static class Part2
{
    public static object Solve()
    {
        string input = Input.Get(4);
        List<string> lines = input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();

        List<string> nouvelleListe = [string.Concat(lines)];
        
        int total = 0;
        foreach (string line in nouvelleListe)
        {
            for (int p = 1; p <= line.Length; p++)
            {
                char[] colonnes = new char[p];
                Array.Fill(colonnes, '?');

                bool valide = true;
                for (int i = 0; i < line.Length; i++)
                {
                    char c = line[i];
                    if (c == '?') continue;

                    int r = i % p;
                    if (colonnes[r] == '?')
                        colonnes[r] = c;
                    else if (colonnes[r] != c)
                    {
                        valide = false;
                        break;
                    }
                }

                if (valide)
                {
                    total += p;
                    break;
                }
            }
        }
        return total;
    }
}