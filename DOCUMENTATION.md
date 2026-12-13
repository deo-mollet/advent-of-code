# Documentation

Solutions de l'Advent of Code 2026 en C# (.NET 10). Ce document explique comment le projet est organisé, comment lancer une solution et comment chaque jour est résolu.

## Lancer une solution

**Dans Rider** : change `JOUR` en haut de `Program.cs`, puis lance. Les deux parties du jour s'affichent.

**En terminal**, depuis la racine :

```bash
dotnet run -- 3      # jour 3, parties 1 et 2
dotnet run -- 3 2    # jour 3, partie 2 seulement
```

Sortie : `Jour 3 · Partie 2 : 1234`.

## Organisation

```
advent-of-code/
├── Program.cs           Choisit le jour et la partie, appelle Solve() par réflexion
├── Input.cs             Input.Get(n) : lit « Jour n/input.txt »
├── Jour 1/ … Jour 12/
│   ├── Part1.cs         namespace JourN, classe Part1, méthode static object Solve()
│   ├── Part2.cs         idem pour la partie 2
│   └── input.txt        l'entrée du jour
├── etoiles.txt          étoiles obtenues par jour (0, 1 ou 2)
└── assets/
    ├── readme.py        génère readme.svg à partir de etoiles.txt
    └── readme.svg       l'image animée affichée par le README
```

### Comment `Program.cs` trouve la solution

`Program.cs` construit le nom `Jour{jour}.Part{partie}`, le cherche avec `Type.GetType`, puis appelle sa méthode statique `Solve`. Il n'y a donc rien à enregistrer : une classe qui respecte le nom est trouvée automatiquement. Si le namespace ou le nom de classe est faux, `Type.GetType` renvoie `null` et le programme plante sur le `!`.

`Solve` renvoie `object` : un `int`, un `long` ou une `string` s'affichent tous de la même façon.

### Comment `Input.cs` trouve le fichier

`Input.Racine()` utilise `[CallerFilePath]` : le compilateur y met le chemin de `Input.cs` sur la machine qui compile. Le fichier d'entrée est donc trouvé peu importe le dossier courant (Rider, terminal, `bin/Debug`…). Limite : si on déplace le dossier du projet, il faut recompiler.

## Ajouter un jour

Les dossiers `Jour 7` à `Jour 12` existent déjà avec un squelette :

```csharp
namespace Jour8;

public static class Part1
{
    public static object Solve()
    {
        string input = Input.Get(8);
        List<string> lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();

        return 0;
    }
}
```

1. Colle l'entrée dans `Jour N/input.txt`.
2. Écris la solution dans `Solve`.
3. Mets `JOUR = N` dans `Program.cs` et lance.

Sur Windows, les lignes peuvent finir par `\r` : `StringSplitOptions.TrimEntries` (jour 4) ou `.TrimEnd('\r')` (jour 3, partie 2) les enlève.

## Les étoiles et l'image du README

Le README est une seule image, `assets/readme.svg`, générée par `assets/readme.py` à partir de `etoiles.txt` :

```
Jour 3 : 2
```

Un hook git `pre-commit` régénère l'image à chaque commit :

```sh
#!/bin/sh
python3 assets/readme.py && git add assets/readme.svg
```

Les hooks ne sont pas versionnés par git. Sur un nouveau clone, recrée-le :

```bash
printf '#!/bin/sh\npython3 assets/readme.py && git add assets/readme.svg\n' > .git/hooks/pre-commit
chmod +x .git/hooks/pre-commit
```

Le script refuse un `etoiles.txt` mal formé (jour hors de 1 à 12, ou plus de 2 étoiles) et le commit est alors bloqué.

## Les solutions

### Jour 1

L'entrée est une liste de nombres, un par ligne. `CountBy` compte combien de fois chaque nombre apparaît.

- **Partie 1** : les 3 nombres **les moins** fréquents ; la réponse est le produit de ces nombres.
- **Partie 2** : pareil avec les 3 nombres **les plus** fréquents.

### Jour 2

Une suite de couleurs (`r o y g b v`) sur une roue qu'on parcourt dans un seul sens, en partant de `r`. Pour chaque couleur, on ajoute la distance à parcourir vers l'avant sur la roue, `(cible - index + 6) % 6`, et 6 de plus quand on retombe sur la même couleur (un tour complet).

- **Partie 1** : dans l'ordre donné.
- **Partie 2** : on trie d'abord les couleurs selon l'ordre `r v b g y o`, puis même calcul.

### Jour 3

Une grille de `#`. On compte des carrés dont les 4 coins sont des `#`.

- **Partie 1** : carrés alignés sur la grille. Pour chaque `#` en (x, y) et chaque `#` plus loin sur la même ligne, à distance d, on vérifie (x, y + d) et (x + d, y + d).
- **Partie 2** : carrés dans n'importe quelle orientation. Pour chaque paire de `#`, on tourne le vecteur de 90° pour obtenir les deux autres coins. Un même carré est trouvé plusieurs fois (à partir de chaque côté) : ses coins triés forment une clé, et un `HashSet` ne le compte qu'une fois. Complexité O(n²) sur le nombre de `#`.

### Jour 4

Chaque ligne contient des lettres et des `?` (joker). On cherche la plus petite période p telle que toutes les positions qui ont le même reste `i % p` portent la même lettre (les `?` s'accordent avec tout).

- **Partie 1** : somme des plus petites périodes de chaque ligne.
- **Partie 2** : la plus petite période de toutes les lignes mises bout à bout.

### Jour 5

L'entrée est une liste de boutons de calculatrice ; chacun devient une fonction `long → long` :

| Bouton | Effet |
|--------|-------|
| `[n]` | ajoute les chiffres de n à droite (ou affiche n si l'écran est à 0) |
| `[*n]` | multiplie par n |
| `[/n]` | division entière par n |
| `[a->b]` | remplace les chiffres a par b dans le nombre affiché |
| `[oct]` | réécrit le nombre en base 8 |
| `[bksp]` | efface le dernier chiffre |

Un parcours en largeur (BFS) part de 0 et applique tous les boutons. Un `HashSet` garde les valeurs déjà vues ; les dépassements de capacité sont ignorés.

- **Partie 1** : toutes les valeurs atteignables en 3 appuis au plus ; réponse = leur somme.
- **Partie 2** : nombre d'appuis illimité, mais l'écran n'a que 4 chiffres ; réponse = la somme de toutes les valeurs atteignables.

### Jour 6

Chaque ligne `a-b,c,d` relie le nœud a aux nœuds b, c et d ; le graphe est non orienté.

- **Partie 1** : on retire en boucle tous les nœuds qui ont 2 voisins ou moins, jusqu'à ce qu'il n'en reste qu'un, ou qu'on ne puisse plus rien retirer. La réponse est le premier nœud restant.
- **Partie 2** : pas encore dans le dépôt.

### Jours 7 à 12

Pas encore résolus dans le dépôt : les fichiers contiennent le squelette ci-dessus.
