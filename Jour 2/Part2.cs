using static System.Net.Mime.MediaTypeNames;

namespace Jour2;

/// <summary>
/// Jour 2, partie 2. Même roue que la partie 1, mais les couleurs sont d'abord triées
/// selon l'ordre r, v, b, g, y, o avant d'être parcourues.
/// </summary>
public static class Part2
{
    /// <returns>Le nombre total de crans parcourus sur la roue.</returns>
    public static object Solve()
    {
        string input = Input.Get(2);
        List<string> lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();

        string ordre = "roygbv";
        string flitre  = "rvbgyo";
        int index = 0;
        int total = 0;

        // Tri selon la position de chaque couleur dans « flitre » ; un caractère inconnu va à la fin.
        string triePerso = new string(lines[0].OrderBy(c =>
        {
            int index = flitre.IndexOf(c);
            return index == -1 ? int.MaxValue : index;}).ToArray());


        foreach (char c in triePerso)
        {
            int cible = ordre.IndexOf(c);
            // Même couleur qu'avant : un tour complet de la roue (6 crans).
            if (cible == index)
            {
                total += 6;
            }

            total += (cible - index + ordre.Length) % ordre.Length;
            index = cible;
        }

        return total;
    }
}
