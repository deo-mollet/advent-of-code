using static System.Net.Mime.MediaTypeNames;

namespace Jour2;

public static class Part2
{
    public static object Solve()
    {
        string input = Input.Get(2);
        List<string> lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();

        string ordre = "roygbv";
        string flitre  = "rvbgyo";
        int index = 0;
        int total = 0;

        string triePerso = new string(lines[0].OrderBy(c =>
        {
            int index = flitre.IndexOf(c);
            return index == -1 ? int.MaxValue : index;}).ToArray());


        foreach (char c in triePerso)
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
