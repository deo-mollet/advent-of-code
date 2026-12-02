using System.Runtime.InteropServices;

namespace Jour2;

public static class Part1
{
    public static object Solve()
    {
        string input = Input.Get(2);
        List<string> lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();

        int total = 0;
        string ordre = "roygbv";
        int indexlettreActuel = 0;
        foreach (char line in lines[0])
        {
            foreach (char lettre in ordre.Skip(indexlettreActuel))
            {
                if (lettre == line)
                {
                    total += 6;
                    indexlettreActuel++;
                    continue;
                }
                else
                {
                    total++;
                    indexlettreActuel++;
                }
                
            }
            
        }
        
        
        
        
        return total;
    }
}
