using System.Runtime.CompilerServices;

public static class Input
{
    // Retourne le contenu de "Jour N/input.txt" (chemin résolu depuis la racine du projet, peu importe le dossier courant).
    public static string Get(int jour) =>
        File.ReadAllText(Path.Combine(Racine(), $"Jour {jour}", "input.txt"));

    private static string Racine([CallerFilePath] string ici = "") => Path.GetDirectoryName(ici)!;
}
