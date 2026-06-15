// ============================================================================
//  MenuAdoption.cs  —  COUCHE PRÉSENTATION
//  Sous-menu des adoptions : créer une demande, lister, faire évoluer le statut.
//  L'ajout applique des règles métier (animal vivant, pas déjà adopté, pas de
//  demande en double).
// ============================================================================

using RefugeAnimaux.coucheAccesBD;
using RefugeAnimaux.classesMetier;

namespace RefugeAnimaux.couchePresentation;

public class MenuAdoption
{
    private readonly AdoptionDAO _dao = new();
    private readonly AnimalDAO _animalDAO = new();
    private readonly PersonneContactDAO _contactDAO = new();
    private readonly SortieDAO _sortieDAO = new();
    private readonly MotifSortieDAO _motifSortieDAO = new();

    public void Afficher()
    {
        bool retour = false;
        while (!retour)
        {
            Console.WriteLine();
            Console.WriteLine("--- ADOPTIONS ---");
            Console.WriteLine("  1. Ajouter une adoption (demande)");
            Console.WriteLine("  2. Lister les adoptions et leur statut");
            Console.WriteLine("  3. Modifier le statut d'une adoption");
            Console.WriteLine("  0. Retour");

            int c = Saisie.LireEntier("Choix", 0, 3);
            try
            {
                switch (c)
                {
                    case 1: Ajouter(); break;
                    case 2: Lister(); break;
                    case 3: ModifierStatut(); break;
                    case 0: retour = true; break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠ Erreur : " + GestionErreurs.Traduire(ex));
                Saisie.Pause();
            }
        }
    }

    private void Ajouter()
    {
        Saisie.Titre("NOUVELLE DEMANDE D'ADOPTION");
        string idAnimal = Saisie.LireTexte("idAnimal");
        var animal = _animalDAO.Consulter(idAnimal);
        if (animal == null) // 1) l'animal doit exister
        {
            Console.WriteLine("⚠ Animal introuvable.");
            Saisie.Pause();
            return;
        }

        // 2) Un animal décédé ne peut pas faire l'objet d'une adoption.
        if (animal.DateDeces.HasValue)
        {
            Console.WriteLine("⚠ Cet animal est décédé : aucune adoption n'est possible.");
            Saisie.Pause();
            return;
        }

        // 3) Un animal déjà adopté (adoption acceptée) ne peut pas être réadopté.
        if (_dao.ADejaUneAdoptionAcceptee(idAnimal))
        {
            Console.WriteLine("⚠ Cet animal a déjà une adoption acceptée.");
            Saisie.Pause();
            return;
        }

        // 4) Le candidat (personne de contact) doit exister.
        int idContact = Saisie.LireEntier("idContact (candidat à l'adoption)");
        if (_contactDAO.Consulter(idContact) == null)
        {
            Console.WriteLine("⚠ Personne de contact introuvable.");
            Saisie.Pause();
            return;
        }

        // 5) Éviter deux demandes identiques (même animal, même candidat).
        if (_dao.ADejaUneDemande(idAnimal, idContact))
        {
            Console.WriteLine("⚠ Cette personne a déjà une demande d'adoption pour cet animal.");
            Saisie.Pause();
            return;
        }

        // Toute nouvelle adoption démarre au statut "demande".
        var a = new Adoption
        {
            IdAnimal  = idAnimal,
            IdContact = idContact,
            DateDemande = DateTime.Today,
            Statut    = StatutAdoption.Demande
        };
        int id = _dao.Ajouter(a);
        Console.WriteLine($"✓ Demande d'adoption créée : id {id}");
        Saisie.Pause();
    }

    private void Lister()
    {
        Saisie.Titre("LISTE DES ADOPTIONS");
        var liste = _dao.ListerToutes();
        if (liste.Count == 0) Console.WriteLine("(aucune)");
        foreach (var a in liste) Console.WriteLine("  - " + a); // ToString() d'Adoption
        Saisie.Pause();
    }

    private void ModifierStatut()
    {
        Saisie.Titre("MODIFIER LE STATUT D'UNE ADOPTION");
        var liste = _dao.ListerToutes();
        // On fait choisir l'adoption à modifier dans la liste affichée.
        int idx = Saisie.ChoisirDansListe("Adoptions", liste, a => a.ToString());
        if (idx < 0) { Saisie.Pause(); return; } // aucune adoption

        var nouveau = LireStatut(); // nouveau statut saisi par l'utilisateur
        var adoption = liste[idx];
        bool ok = _dao.ModifierStatut(adoption.IdAdoption, nouveau);

        if (ok && nouveau == StatutAdoption.Acceptee)
        {
            EnregistrerSortieAdoptionSiNecessaire(adoption);
        }

        Console.WriteLine(ok ? "✓ Statut modifié" : "⚠ Échec");
        Saisie.Pause();
    }

    private void EnregistrerSortieAdoptionSiNecessaire(Adoption adoption)
    {
        bool animalEncoreAuRefuge = _animalDAO
            .ListerAuRefuge()
            .Any(a => a.IdAnimal.Trim() == adoption.IdAnimal.Trim());

        if (!animalEncoreAuRefuge)
        {
            Console.WriteLine("  Sortie adoption déjà enregistrée ou animal déjà sorti du refuge.");
            return;
        }

        var motifAdoption = _motifSortieDAO
            .ListerTous()
            .FirstOrDefault(m => m.Libelle == "adoption");

        if (motifAdoption == null)
        {
            Console.WriteLine("  ⚠ Statut modifié, mais le motif de sortie 'adoption' est introuvable.");
            return;
        }

        var sortie = new Sortie
        {
            DateSortie = DateTime.Today,
            IdAnimal = adoption.IdAnimal,
            IdMotifSortie = motifAdoption.IdMotifSortie,
            IdContact = adoption.IdContact
        };

        int idSortie = _sortieDAO.Ajouter(sortie);
        Console.WriteLine($"  Sortie du refuge enregistrée automatiquement : id {idSortie}");
    }

    // Lecture du statut (texte -> enum), reboucle si saisie invalide.
    private static StatutAdoption LireStatut()
    {
        Console.WriteLine("Statuts : demande / acceptee / rejet_environnement / rejet_comportement");
        while (true)
        {
            Console.Write("Nouveau statut : ");
            var s = (Console.ReadLine() ?? "").Trim();
            try { return EnumsConversion.ToStatutAdoption(s); }
            catch { Console.WriteLine("  ⚠ valeur invalide"); }
        }
    }
}
