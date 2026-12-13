// ▶ dans Rider : change JOUR ici, puis lance. (En terminal : dotnet run -- <jour> <partie> marche toujours.)
const int JOUR = 6;

// Arguments facultatifs : le jour, puis la partie. Sans partie, les deux sont lancées.
int day = args.Length > 0 ? int.Parse(args[0]) : JOUR;
int[] parts = args.Length > 1 ? [int.Parse(args[1])] : [1, 2];

// Chaque solution est la classe JourN.PartN avec une méthode statique Solve() : on la retrouve par son nom.
// Si la classe n'existe pas (mauvais namespace ou nom), GetType renvoie null et le programme plante ici.
foreach (int part in parts)
{
    var solve = Type.GetType($"Jour{day}.Part{part}")!.GetMethod("Solve")!;
    Console.WriteLine($"Jour {day} · Partie {part} : {solve.Invoke(null, null)}");
}
