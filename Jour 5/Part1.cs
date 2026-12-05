using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Jour5;

public static class Part1
{
    public static object Solve()
    {
        string input = Input.Get(5);
        List<string> lines = input.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();

        // 1. Convertir chaque texte de bouton en une vraie fonction C#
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
        
        int maxAppuis = 3; 
        HashSet<long> resultatsUniques = TrouverToutesPossibilites(0, boutons, maxAppuis);

        return resultatsUniques.Sum();
    }

    static HashSet<long> TrouverToutesPossibilites(long depart, List<Func<long, long>> boutons, int maxAppuis)
    {
        HashSet<long> dejaVus = new HashSet<long> { depart };
        Queue<(long valeur, int coups)> file = new Queue<(long, int)>();
        file.Enqueue((depart, 0));

        while (file.Count > 0)
        {
            var (actuel, coups) = file.Dequeue();

            if (coups >= maxAppuis)
                continue;

            foreach (var operation in boutons)
            {
                try
                {
                    long suivant = operation(actuel);

                    if (dejaVus.Add(suivant))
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
