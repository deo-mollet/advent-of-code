
namespace Jour3;

public static class Part2
{
    public static object Solve()
    {
        string input = Input.Get(3);

        List<string> lines = input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.TrimEnd('\r'))
            .ToList();

        int total = 0;
        int y = 0;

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
