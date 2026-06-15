// ============================================================================
//  PersonneContact.cs - COUCHE METIER
//  Toute personne en lien avec le refuge. Une meme personne peut avoir
//  plusieurs roles: benevole, adoptant, candidat, famille_accueil.
// ============================================================================

namespace RefugeAnimaux.classesMetier;

public class PersonneContact
{
    public int IdContact { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;

    public string? RegistreNational { get; set; }
    public string? Rue { get; set; }
    public string? Cp { get; set; }
    public string? Localite { get; set; }
    public string? GSM { get; set; }
    public string? Telephone { get; set; }
    public string? Email { get; set; }
    public List<TypeContact> Roles { get; set; } = new();

    public override string ToString()
    {
        var roles = Roles.Count == 0
            ? "(aucun)"
            : string.Join(", ", Roles.Select(r => r.ToDb()));

        var adresse = string.Join(", ", new[] { Rue, Cp, Localite }
            .Where(s => !string.IsNullOrWhiteSpace(s)));

        return $"[{IdContact}] {Prenom} {Nom}\n" +
               $"  Roles             : {roles}\n" +
               $"  Registre national : {RegistreNational ?? "(non communique)"}\n" +
               $"  Adresse           : {(adresse.Length == 0 ? "(non communiquee)" : adresse)}\n" +
               $"  GSM               : {GSM ?? "-"}    Telephone : {Telephone ?? "-"}\n" +
               $"  Email             : {Email ?? "-"}";
    }
}
