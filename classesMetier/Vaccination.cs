// ============================================================================
//  Vaccination.cs  —  COUCHE MÉTIER
//  Un vaccin appliqué (ou prévu) pour un animal précis, à une date donnée.
//  Fait le lien entre un Animal et un Vaccin du catalogue.
// ============================================================================

namespace RefugeAnimaux.classesMetier;

public class Vaccination
{
    public int IdVaccination { get; set; }               // clé primaire
    public DateTime DateVaccin { get; set; }             // date du vaccin
    public bool Fait { get; set; }                       // effectué (true) ou seulement prévu (false)
    public string IdAnimal { get; set; } = string.Empty; // quel animal
    public int IdVaccin { get; set; }                    // quel vaccin du catalogue

    // Champ joint : rempli par jointure avec la table VACCIN pour l'affichage.
    public string? NomVaccin { get; set; }

    public override string ToString()
    {
        // On utilise le nom du vaccin si on l'a (jointure), sinon son id.
        var nom = NomVaccin ?? $"vaccin #{IdVaccin}";
        return $"[{IdVaccination}] {DateVaccin:dd/MM/yyyy} - {nom} - " +
               (Fait ? "fait" : "non fait");
    }
}
