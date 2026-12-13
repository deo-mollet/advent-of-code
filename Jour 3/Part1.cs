namespace Jour3;

/// <summary>
/// Jour 3, partie 1. Une grille de '#'. On compte les carrés alignés sur la grille
/// dont les 4 coins sont des '#'.
/// </summary>
public static class Part1
{
    /// <returns>Le nombre de carrés trouvés.</returns>
    public static object Solve()
    {
        string input = Input.Get(3);
        List<string> lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();

        int total = 0;
        int y = 0;

        foreach (string ligne in lines)
        {
            int x = 0;

            foreach (char caseMap in ligne)
            {
                if (caseMap == '#')
                {
                    // (x, y) est le coin haut gauche. Chaque '#' plus loin sur la même ligne donne un côté
                    // de longueur distance : on vérifie les deux coins du bas.
                    int distance = 1;

                    foreach (char car in ligne.Skip(x + 1))
                    {
                        if (car == '#')
                        {
                            try
                            {
                                if (lines[y + distance][x] == '#' &&
                                    lines[y + distance][x + distance] == '#')
                                {
                                    total++;
                                }
                            }
                            // Le carré sort de la grille par le bas : il n'existe pas.
                            catch (ArgumentOutOfRangeException)
                            {
                                
                            }
                        }

                        distance++;
                    }
                }

                x++;
            }

            y++;
        }

        return total;
    }
}