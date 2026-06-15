// ============================================================================
//  Animal.cs  —  COUCHE MÉTIER
//  Classe "métier" (POCO) représentant un animal du refuge. Une classe métier
//  ne fait QUE porter des données + quelques calculs simples ; elle ne parle
//  jamais à la base de données (c'est le rôle des DAO).
// ============================================================================

namespace RefugeAnimaux.classesMetier;

/// <summary>
/// Animal du refuge. L'identifiant est de la forme yymmdd99999.
/// </summary>
public class Animal
{
    // -------- Propriétés (les "champs" de l'animal) --------
    // "get; set;" = propriété auto : on peut lire et écrire la valeur.
    // "= string.Empty" évite que la chaîne vaille null par défaut.
    public string IdAnimal { get; set; } = string.Empty;   // ex. "240115" + "00001"
    public string Nom { get; set; } = string.Empty;
    public TypeAnimal Type { get; set; }                   // Chat ou Chien (enum)
    public Sexe Sexe { get; set; }                         // M ou F (enum)
    public List<string> Couleurs { get; set; } = new();    // un animal peut avoir plusieurs couleurs

    public bool Sterilise { get; set; }                    // vrai/faux

    // Le "?" après DateTime signifie "nullable" : la date peut être absente (null),
    // utile quand l'info est inconnue (pas encore stérilisé, encore en vie, etc.).
    public DateTime? DateSterilisation { get; set; }
    public DateTime? DateNaissance { get; set; }
    public DateTime? DateDeces { get; set; }
    public string? Description { get; set; }
    public string? Particularites { get; set; }

    /// <summary>
    /// Date d'entrée au refuge, déduite des 6 premiers chiffres de l'identifiant (yymmdd).
    /// Retourne null si l'identifiant n'est pas exploitable.
    /// </summary>
    // Astuce du projet : la date d'entrée n'est pas stockée à part, elle est
    // "encodée" dans le début de l'identifiant. Cette méthode la reconstruit.
    public DateTime? DateEntreeRefuge()
    {
        // On vérifie qu'il y a au moins 6 caractères, PUIS on tente de lire
        // les 6 premiers (Substring(0,6)) comme une date au format "yyMMdd".
        // TryParseExact ne lève pas d'exception : il renvoie true/false et
        // place le résultat dans "d" (le "out var d").
        if (IdAnimal.Length >= 6 &&
            DateTime.TryParseExact(IdAnimal.Substring(0, 6), "yyMMdd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var d))
            return d;
        return null; // identifiant trop court ou mal formé
    }

    // ToString() est appelée automatiquement quand on affiche l'objet
    // (Console.WriteLine(animal)). On la redéfinit ("override") pour produire
    // une fiche lisible plutôt que le nom de la classe.
    public override string ToString()
    {
        // Si l'animal a des couleurs, on les colle séparées par des virgules.
        var couleurs = Couleurs.Count > 0 ? string.Join(", ", Couleurs) : "(aucune)";

        // $"..." = chaîne interpolée : on insère directement les valeurs entre { }.
        // L'opérateur "?? " affiche un texte de remplacement quand la valeur est null.
        return $"[{IdAnimal}] {Nom} - {Type} - {Sexe}\n" +
               $"  Couleurs        : {couleurs}\n" +
               $"  Stérilisé       : {(Sterilise ? "oui" : "non")}" +
               (DateSterilisation.HasValue ? $" (le {DateSterilisation:dd/MM/yyyy})" : "") + "\n" +
               $"  Date naissance  : {DateNaissance?.ToString("dd/MM/yyyy") ?? "(inconnue)"}\n" +
               $"  Date décès      : {DateDeces?.ToString("dd/MM/yyyy") ?? "(en vie)"}\n" +
               $"  Description     : {Description ?? "(aucune)"}\n" +
               $"  Particularités  : {Particularites ?? "(aucune)"}";
    }
}
