// ============================================================================
//  FamilleAccueil.cs  —  COUCHE MÉTIER
//  Période pendant laquelle un animal est hébergé temporairement chez une
//  personne de contact (la "famille d'accueil"). DateFin null = accueil en cours.
// ============================================================================

namespace RefugeAnimaux.classesMetier;

public class FamilleAccueil
{
    public int IdAccueil { get; set; }                   // clé primaire
    public DateTime DateDebut { get; set; }              // début de l'accueil
    public DateTime? DateFin { get; set; }               // fin (null = toujours en cours)
    public string IdAnimal { get; set; } = string.Empty; // animal accueilli
    public int IdContact { get; set; }                   // la famille (personne de contact)

    // Champs joints (utiles à l'affichage) — voir explication dans Adoption.cs.
    public string? NomAnimal { get; set; }
    public string? NomContact { get; set; }
    public string? PrenomContact { get; set; }

    public override string ToString()
    {
        // "en cours" tant qu'il n'y a pas de date de fin.
        var fin = DateFin.HasValue ? DateFin.Value.ToString("dd/MM/yyyy") : "en cours";
        // Nom de la famille si connu, sinon "contact #<id>".
        var contact = (PrenomContact != null || NomContact != null)
            ? $"{PrenomContact} {NomContact}".Trim()
            : $"contact #{IdContact}";
        return $"[{IdAccueil}] {DateDebut:dd/MM/yyyy} → {fin} | animal {IdAnimal}" +
               (NomAnimal != null ? $" ({NomAnimal})" : "") +
               $" | famille : {contact}";
    }
}
