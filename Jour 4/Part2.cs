namespace Jour4;

/// <summary>
/// Jour 4, partie 2. Même recherche de la plus petite période que la partie 1,
/// mais sur toutes les lignes mises bout à bout.
/// </summary>
public static class Part2
{
    /// <returns>La plus petite période du texte complet.</returns>
    public static object Solve()
    {
        string input = Input.Get(4);
        List<string> lines = input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();

        // Une seule « ligne » : toutes les lignes concaténées.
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