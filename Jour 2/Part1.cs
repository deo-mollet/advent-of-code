using System.Runtime.InteropServices;

namespace Jour2;

/// <summary>
/// Jour 2, partie 1. La première ligne est une suite de couleurs (r, o, y, g, b, v) placées sur une roue.
/// On part de r et on avance toujours dans le même sens jusqu'à chaque couleur de la suite.
/// </summary>
public static class Part1
{
    /// <returns>Le nombre total de crans parcourus sur la roue.</returns>
    public static object Solve()
    {
        string input = Input.Get(2);
        List<string> lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();

        // L'ordre des couleurs sur la roue ; index = la couleur où l'on se trouve.
        string ordre = "roygbv";
        int index = 0;
        int total = 0;

        foreach (char c in lines[0])
        {
            int cible = ordre.IndexOf(c);
            // Même couleur qu'avant : un tour complet de la roue (6 crans).
            if (cible == index)
            {
                total += 6;
            }

            // Distance vers l'avant ; le + ordre.Length évite un reste négatif.
            total += (cible - index + ordre.Length) % ordre.Length;
            index = cible;
        }

        return total;
    }
}
