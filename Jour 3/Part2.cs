
namespace Jour3;

/// <summary>
/// Jour 3, partie 2. Même grille, mais les carrés peuvent être tournés dans n'importe quel sens.
/// Pour chaque paire de '#', on tourne le vecteur qui les relie de 90° pour trouver les deux autres coins.
/// Complexité : O(n²) sur le nombre de '#'.
/// </summary>
public static class Part2
{
    /// <returns>Le nombre de carrés différents trouvés.</returns>
    public static object Solve()
    {
        string input = Input.Get(3);

        List<string> lines = input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.TrimEnd('\r'))
            .ToList();

        int total = 0;
        int y = 0;

        // Un même carré est trouvé à partir de plusieurs de ses côtés : on ne le compte qu'une fois.
        HashSet<string> carres = new();

        foreach (string ligne in lines)
        {
            int x = 0;

            foreach (char caseMap in ligne)
            {
                if (caseMap == '#')
                {
                    int distancey = 0;

                    foreach (string ligne2 in lines)
                    {
                        int distancex = 0;

                        foreach (char car in ligne2)
                        {
                            if (car == '#')
                            {
                                int dx = distancex - x;
                                int dy = distancey - y;

                                if (dx != 0 || dy != 0)
                                {
                                    // Vecteur (dx, dy) tourné de 90° : (-dy, dx). Les deux autres coins sont
                                    // (x, y) et (distancex, distancey) décalés de ce vecteur.
                                    int x3 = x - dy;
                                    int y3 = y + dx;

                                    int x4 = distancex - dy;
                                    int y4 = distancey + dx;
                                    
                                    if (y3 >= 0 && y3 < lines.Count &&
                                        y4 >= 0 && y4 < lines.Count &&
                                        x3 >= 0 && x3 < lines[y3].Length &&
                                        x4 >= 0 && x4 < lines[y4].Length)
                                    {
                                        if (lines[y3][x3] == '#' &&
                                            lines[y4][x4] == '#')
                                        {
                                            var coins = new (int X, int Y)[]
                                            {
                                                (x, y),
                                                (distancex, distancey),
                                                (x3, y3),
                                                (x4, y4)
                                            };

                                            // Clé du carré : ses 4 coins triés, la même quel que soit le côté de départ.
                                            string key = string.Join(";",
                                                coins.OrderBy(p => p.Y)
                                                     .ThenBy(p => p.X)
                                                     .Select(p => $"{p.X},{p.Y}"));

                                            if (carres.Add(key))
                                            {
                                                total++;
                                            }
                                        }
                                    }
                                }
                            }

                            distancex++;
                        }

                        distancey++;
                    }
                }

                x++;
            }

            y++;
        }

        return total;
    }
}
