// Usage : dotnet run -- <jour> <partie>   ex. dotnet run -- 3 2
int day = int.Parse(args[0]), part = int.Parse(args[1]);
var solve = Type.GetType($"Jour{day}.Part{part}")!.GetMethod("Solve")!;
Console.WriteLine(solve.Invoke(null, null));
