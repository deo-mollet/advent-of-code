// ▶ dans Rider : change JOUR ici, puis lance. (En terminal : dotnet run -- <jour> <partie> marche toujours.)
const int JOUR = 1;

int day = args.Length > 0 ? int.Parse(args[0]) : JOUR;
int[] parts = args.Length > 1 ? [int.Parse(args[1])] : [1, 2];

foreach (int part in parts)
{
    var solve = Type.GetType($"Jour{day}.Part{part}")!.GetMethod("Solve")!;
    Console.WriteLine($"Jour {day} · Partie {part} : {solve.Invoke(null, null)}");
}
