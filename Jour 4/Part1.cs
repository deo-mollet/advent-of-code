namespace Jour4;

/// <summary>
/// Jour 4, partie 1. Chaque ligne contient des lettres et des '?' (joker).
/// Pour chaque ligne, on cherche la plus petite période p : toutes les positions i qui ont
/// le même reste i % p portent la même lettre (un '?' s'accorde avec tout).
/// </summary>
public static class Part1
{
    /// <returns>La somme des plus petites périodes de chaque ligne.</returns>
    public static object Solve()
    {
        string input = Input.Get(4);
        List<string> lines = input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();

        int total = 0;
        foreach (string line in lines)
        {
            // On essaie p = 1, 2, 3… ; p = longueur de la ligne marche toujours.
            // colonnes[r] retient la lettre vue pour le reste r ('?' tant qu'aucune).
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