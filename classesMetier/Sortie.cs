// ============================================================================
//  Sortie.cs  —  COUCHE MÉTIER
//  Représente le départ d'un animal du refuge (adoption, décès, transfert...).
//  C'est le miroir d'Entree.
// ============================================================================

namespace RefugeAnimaux.classesMetier;

public class Sortie
{
    public int IdSortie { get; set; }                      // clé primaire (générée par la base)
    public DateTime DateSortie { get; set; }               // date de départ
    public string IdAnimal { get; set; } = string.Empty;   // quel animal sort (clé étrangère)
    public int IdMotifSortie { get; set; }                 // pourquoi -> table MOTIF_SORTIE
    public int? IdContact { get; set; }                    // qui le récupère (optionnel)
}
