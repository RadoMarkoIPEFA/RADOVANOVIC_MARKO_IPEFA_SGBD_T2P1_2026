// ============================================================================
//  Compatibilite.cs  —  COUCHE MÉTIER
//  Une information de comportement : "ce chat est-il OK avec les chiens ?",
//  "avec un jardin ?", etc. Un animal peut avoir plusieurs compatibilités.
// ============================================================================

namespace RefugeAnimaux.classesMetier;

public class Compatibilite
{
    public int IdCompat { get; set; }                    // clé primaire
    public TypeCompatibilite Type { get; set; }          // avec quoi : chat, enfant, jardin... (enum)
    public ValeurCompatibilite Valeur { get; set; }      // résultat : oui / non / non testé (enum)
    public string? Description { get; set; }             // précision libre (optionnelle)
    public string IdAnimal { get; set; } = string.Empty; // l'animal concerné

    public override string ToString()
    {
        // On affiche le type et la valeur ; on ajoute la description seulement
        // si elle existe (IsNullOrWhiteSpace = null OU vide OU que des espaces).
        return $"[{IdCompat}] {Type} : {Valeur}" +
               (string.IsNullOrWhiteSpace(Description) ? "" : $" — {Description}");
    }
}
