using System.Runtime.CompilerServices;

/// <summary>Lecture des fichiers d'entrée, partagée par toutes les solutions.</summary>
public static class Input
{
    /// <summary>
    /// Retourne le contenu de "Jour N/input.txt" (chemin résolu depuis la racine du projet, peu importe le dossier courant).
    /// </summary>
    /// <param name="jour">Le numéro du jour, de 1 à 12.</param>
    public static string Get(int jour) =>
        File.ReadAllText(Path.Combine(Racine(), $"Jour {jour}", "input.txt"));

    /// <summary>
    /// Dossier du projet. <c>[CallerFilePath]</c> est rempli par le compilateur avec le chemin de ce fichier :
    /// ne jamais passer d'argument. Déplacer le projet demande de recompiler.
    /// </summary>
    public static string Racine([CallerFilePath] string ici = "") => Path.GetDirectoryName(ici)!;
}
