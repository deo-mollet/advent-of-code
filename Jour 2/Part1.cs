using System.Runtime.InteropServices;

namespace Jour2;

public static class Part1
{
    public static object Solve()
    {
        string input = Input.Get(2);
        List<string> lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();

        string ordre = "roygbv";
        int index = 0;
        int total = 0;

        foreach (char c in lines[0])
        {
            int cible = ordre.IndexOf(c);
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
