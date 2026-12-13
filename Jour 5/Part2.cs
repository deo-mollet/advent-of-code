using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Jour5;

/// <summary>
/// Jour 5, partie 2. Mêmes boutons que la partie 1, mais nombre d'appuis illimité :
/// c'est l'écran de 4 chiffres qui borne la recherche.
/// </summary>
public static class Part2
{
    /// <returns>La somme de toutes les valeurs atteignables, 0 compris.</returns>
    public static object Solve()
    {
        string input = Input.Get(5);
        List<string> lines = input.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
        
        // Chaque bouton devient une fonction : valeur affichée -> nouvelle valeur.
        List<Func<long, long>> boutons = new List<Func<long, long>>();

        foreach (string line in lines)
        {
            Match match = Regex.Match(line, @"\[(\d+)->(\d+)\]");

            if (int.TryParse(line.Split('[', ']')[1], out int nombre1))
            {
                boutons.Add(actuel => actuel == 0 ? nombre1 : long.Parse($"{actuel}{nombre1}"));
            }
            else if (line[1] == '*' && int.TryParse(line.Split('*', ']')[1], out int nombre2))
            {
                boutons.Add(actuel => actuel * nombre2);
            }
            else if (line[1] == '/' && int.TryParse(line.Split('/', ']')[1], out int nombre3))
            {
                boutons.Add(actuel => actuel / nombre3);
            }
            else if (match.Success)
            {
                string a = match.Groups[1].Value;
                string b = match.Groups[2].Value;
                boutons.Add(actuel => long.Parse($"{actuel}".Replace(a, b)));
            }
            else if (line == "[oct]")
            {
                boutons.Add(actuel => long.Parse(Convert.ToString(actuel, 8)));
            }
            else if (line == "[bksp]")
            {
                boutons.Add(actuel => actuel / 10);
            }
        }
        
        HashSet<long> resultatsUniques = TrouverToutesPossibilites(0, boutons);

        return resultatsUniques.Sum();
    }

    /// <summary>
    /// Parcours en largeur (BFS) depuis <paramref name="depart"/> : applique chaque bouton à chaque valeur
    /// atteinte, tant que le résultat tient sur 4 chiffres. Se termine car il y a peu de valeurs possibles.
    /// </summary>
    /// <returns>Toutes les valeurs atteintes, départ compris.</returns>
    static HashSet<long> TrouverToutesPossibilites(long depart, List<Func<long, long>> boutons)
    {
        HashSet<long> dejaVus = new HashSet<long> { depart };
        Queue<(long valeur, int coups)> file = new Queue<(long, int)>();
        file.Enqueue((depart, 0));

        while (file.Count > 0)
        {
            var (actuel, coups) = file.Dequeue();

            foreach (var operation in boutons)
            {
                try
                {
                    long suivant = operation(actuel);

                    if ($"{suivant}".Length <= 4 && dejaVus.Add(suivant))
                    {
                        file.Enqueue((suivant, coups + 1));
                    }
                }
                catch
                {
                    //(OverflowException)
                }
            }
        }

        return dejaVus;
    }
}
