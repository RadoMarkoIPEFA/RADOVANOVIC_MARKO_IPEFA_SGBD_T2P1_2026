// ============================================================================
//  Saisie.cs  —  COUCHE PRÉSENTATION (boîte à outils)
//  Classe utilitaire qui regroupe TOUTES les lectures clavier avec validation.
//  Au lieu de réécrire "lire un entier et vérifier que c'en est bien un" dans
//  chaque menu, on centralise ici. Chaque méthode reboucle tant que la saisie
//  n'est pas valide -> l'utilisateur ne peut pas "casser" le programme.
// ============================================================================

using System.Globalization; // pour CultureInfo (analyse des dates)

namespace RefugeAnimaux.couchePresentation;

/// <summary>
/// Helpers d'entrée/sortie console : lectures avec validation,
/// affichage de tableaux et de menus.
/// </summary>
// "static" : toutes les méthodes s'appellent via Saisie.Xxx(...), sans créer d'objet.
internal static class Saisie
{
    private static string LireInline(string texteInvite)
    {
        Console.Write(texteInvite + " ");
        Console.Out.Flush();
        return LireLigneAuClavier();
    }

    private static string LireLigneAuClavier()
    {
        var saisie = new System.Text.StringBuilder();

        while (true)
        {
            var touche = Console.ReadKey(intercept: true);

            if (touche.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return saisie.ToString();
            }

            if (touche.Key == ConsoleKey.Backspace)
            {
                if (saisie.Length > 0)
                {
                    saisie.Length--;
                    Console.Write("\b \b");
                }
                continue;
            }

            if (char.IsControl(touche.KeyChar)) continue;

            saisie.Append(touche.KeyChar);
            Console.Write(touche.KeyChar);
        }
    }

    // Lit un texte. Si "obligatoire" (défaut), reboucle tant que c'est vide.
    public static string LireTexte(string libelle, bool obligatoire = true)
    {
        while (true) // boucle infinie : on ne sort que par "return"
        {
            var s = LireInline($"{libelle} :"); // ReadLine peut renvoyer null -> on met "" à la place
            s = s.Trim();                     // enlève espaces avant/après
            if (!obligatoire || s.Length > 0) return s; // valide -> on renvoie
            Console.WriteLine("  ⚠ champ obligatoire.");  // sinon on redemande
        }
    }

    public static string LireTexteMin(string libelle, int longueurMin)
    {
        while (true)
        {
            string valeur = LireTexte(libelle);
            if (valeur.Length >= longueurMin) return valeur;
            Console.WriteLine($"  ⚠ minimum {longueurMin} caractères.");
        }
    }

    // Lit un texte facultatif : renvoie null si l'utilisateur laisse vide.
    public static string? LireTexteOptionnel(string libelle)
    {
        var s = LireInline($"{libelle} (vide si aucun) :").Trim();
        return s.Length == 0 ? null : s;
    }

    // Lit un entier, avec bornes facultatives min/max. Reboucle tant que c'est invalide.
    public static int LireEntier(string libelle, int? min = null, int? max = null)
    {
        while (true)
        {
            Console.Write($"{libelle} : ");
            Console.Out.Flush();
            var s = LireLigneAuClavier().Trim();
            // int.TryParse : tente de convertir en entier SANS planter.
            // Renvoie true/false et place le résultat dans "v".
            if (int.TryParse(s, out int v))
            {
                // "continue" = on repart au début de la boucle (on redemande).
                if (min.HasValue && v < min.Value) { Console.WriteLine($"  ⚠ minimum {min}"); continue; }
                if (max.HasValue && v > max.Value) { Console.WriteLine($"  ⚠ maximum {max}"); continue; }
                return v; // dans les bornes -> OK
            }
            Console.WriteLine("  ⚠ entrez un nombre entier.");
        }
    }

    // Lit un entier facultatif : null si vide, null aussi (avec avertissement) si pas un entier.
    public static int? LireEntierOptionnel(string libelle)
    {
        var s = LireInline($"{libelle} (vide si aucun) :").Trim();
        if (s.Length == 0) return null;
        if (int.TryParse(s, out int v)) return v;
        Console.WriteLine("  ⚠ valeur ignorée (pas un entier).");
        return null;
    }

    // Lit une réponse oui/non et renvoie un booléen. Accepte plusieurs formulations.
    public static bool LireBool(string libelle)
    {
        while (true)
        {
            var s = LireInline($"{libelle} (o/n) :").Trim().ToLower();
            // "s is "o" or "oui" ..." = test multiple compact (pattern matching).
            if (s is "o" or "oui" or "y" or "yes") return true;
            if (s is "n" or "non" or "no") return false;
            Console.WriteLine("  ⚠ répondez par o ou n.");
        }
    }

    // Lit une date obligatoire. Accepte plusieurs formats d'entrée.
    public static DateTime LireDate(string libelle)
    {
        while (true)
        {
            var s = LireInline($"{libelle} (jj/mm/aaaa) :").Trim();
            // TryParseExact avec une LISTE de formats : 01/02/2024, 1/2/2024 ou 2024-02-01.
            // InvariantCulture = on ne dépend pas des réglages régionaux de la machine.
            if (DateTime.TryParseExact(s, new[] { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd" },
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                return d;
            Console.WriteLine("  ⚠ format attendu : jj/mm/aaaa.");
        }
    }

    // Lit une date facultative : null si l'utilisateur laisse vide.
    public static DateTime? LireDateOptionnelle(string libelle)
    {
        while (true)
        {
            var s = LireInline($"{libelle} (jj/mm/aaaa, vide si aucune) :").Trim();
            if (s.Length == 0) return null;
            if (DateTime.TryParseExact(s, new[] { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd" },
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                return d;
            Console.WriteLine("  ⚠ format attendu : jj/mm/aaaa.");
        }
    }

    public static (DateTime Date, bool MoisAnneeSeulement) LireDateOuMoisAnnee(string libelle)
    {
        while (true)
        {
            var s = LireInline($"{libelle} (jj/mm/aaaa ou mm/aaaa) :").Trim();
            if (DateTime.TryParseExact(s, new[] { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd" },
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateComplete))
                return (dateComplete, false);

            if (DateTime.TryParseExact(s, new[] { "MM/yyyy", "M/yyyy" },
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var moisAnnee))
                return (new DateTime(moisAnnee.Year, moisAnnee.Month, 1), true);

            Console.WriteLine("  ⚠ format attendu : jj/mm/aaaa ou mm/aaaa.");
        }
    }

    /// <summary>
    /// Affiche une liste numérotée et demande à l'utilisateur d'en choisir un élément.
    /// Renvoie l'index choisi ou -1 si la liste est vide.
    /// </summary>
    // Méthode GÉNÉRIQUE : "<T>" = elle marche pour n'importe quel type (animaux,
    // vaccins, motifs...). "formater" est une fonction qui dit comment afficher
    // chaque élément. C'est très réutilisé dans tous les menus.
    public static int ChoisirDansListe<T>(string titre, IList<T> elements,
                                          Func<T, string> formater)
    {
        if (elements.Count == 0)
        {
            Console.WriteLine($"({titre} : aucun élément)");
            return -1; // -1 = code "rien à choisir", testé par l'appelant
        }
        Console.WriteLine();
        Console.WriteLine(titre);
        // On affiche "1. ...", "2. ..." (i+1 car l'humain compte à partir de 1).
        for (int i = 0; i < elements.Count; i++)
            Console.WriteLine($"  {i + 1}. {formater(elements[i])}");
        // L'utilisateur choisit de 1 à N ; on renvoie l'index 0..N-1 (d'où le "- 1").
        return LireEntier("Choix", 1, elements.Count) - 1;
    }

    // Met le programme en pause jusqu'à ce que l'utilisateur appuie sur Entrée.
    // Pratique pour laisser le temps de lire un résultat avant de réafficher le menu.
    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("(appuyez sur Entrée pour continuer)");
        Console.ReadLine();
    }

    // Affiche un titre encadré pour structurer l'écran.
    public static void Titre(string titre)
    {
        Console.WriteLine();
        Console.WriteLine("=== " + titre + " ===");
    }
}
