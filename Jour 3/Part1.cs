namespace Jour3;

public static class Part1
{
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