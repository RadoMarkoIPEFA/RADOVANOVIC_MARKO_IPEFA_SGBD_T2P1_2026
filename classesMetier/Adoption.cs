// ============================================================================
//  Adoption.cs - COUCHE METIER
//  Represente une demande d'adoption pour un animal et un candidat.
// ============================================================================

namespace RefugeAnimaux.classesMetier;

public class Adoption
{
    public int IdAdoption { get; set; }
    public StatutAdoption Statut { get; set; }
    public DateTime DateDemande { get; set; } = DateTime.Today;
    public string IdAnimal { get; set; } = string.Empty;
    public int IdContact { get; set; }

    public string? NomAnimal { get; set; }
    public string? NomContact { get; set; }
    public string? PrenomContact { get; set; }

    public override string ToString()
    {
        var contact = (PrenomContact != null || NomContact != null)
            ? $"{PrenomContact} {NomContact}".Trim()
            : $"contact #{IdContact}";

        return $"[{IdAdoption}] {IdAnimal}" +
               (NomAnimal != null ? $" ({NomAnimal})" : "") +
               $" | demande : {DateDemande:dd/MM/yyyy}" +
               $" | candidat : {contact} | statut : {Statut.ToDb()}";
    }
}
