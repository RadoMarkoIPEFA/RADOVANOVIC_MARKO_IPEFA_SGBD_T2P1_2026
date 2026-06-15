// ============================================================================
//  Entree.cs  —  COUCHE MÉTIER
//  Représente l'arrivée d'un animal au refuge (le "moment" où il entre).
// ============================================================================

namespace RefugeAnimaux.classesMetier;

public class Entree
{
    public int IdEntree { get; set; }                      // clé primaire (générée par la base)
    public DateTime DateEntree { get; set; }               // date d'arrivée
    public string IdAnimal { get; set; } = string.Empty;   // quel animal entre (clé étrangère)
    public int IdMotifEntree { get; set; }                 // pourquoi (abandon, trouvé...) -> table MOTIF_ENTREE
    public int? IdContact { get; set; }                    // qui l'amène (optionnel, d'où le "?")
}
