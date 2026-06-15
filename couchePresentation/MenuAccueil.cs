// ============================================================================
//  MenuAccueil.cs  —  COUCHE PRÉSENTATION
//  Sous-menu des familles d'accueil. L'ajout applique plusieurs règles métier
//  (animal vivant, pas d'accueil déjà en cours, dates cohérentes, pas de
//  chevauchement) avant d'autoriser l'enregistrement.
// ============================================================================

using RefugeAnimaux.coucheAccesBD;
using RefugeAnimaux.classesMetier;

namespace RefugeAnimaux.couchePresentation;

public class MenuAccueil
{
    // Trois DAO : l'accueil lui-même + vérifier l'animal + vérifier le contact.
    private readonly FamilleAccueilDAO _dao = new();
    private readonly AnimalDAO _animalDAO = new();
    private readonly PersonneContactDAO _contactDAO = new();

    public void Afficher()
    {
        bool retour = false;
        while (!retour)
        {
            Console.WriteLine();
            Console.WriteLine("--- FAMILLES D'ACCUEIL ---");
            Console.WriteLine("  1. Ajouter un accueil pour un animal");
            Console.WriteLine("  2. Lister les familles d'accueil par lesquelles un animal est passé");
            Console.WriteLine("  3. Lister les animaux accueillis par une famille");
            Console.WriteLine("  0. Retour");

            int c = Saisie.LireEntier("Choix", 0, 3);
            try
            {
                switch (c)
                {
                    case 1: Ajouter(); break;
                    case 2: ListerParAnimal(); break;
                    case 3: ListerParFamille(); break;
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
        Saisie.Titre("AJOUTER UN ACCUEIL");
        string idAnimal = Saisie.LireTexte("idAnimal");
        var animal = _animalDAO.Consulter(idAnimal);
        if (animal == null) // 1) l'animal doit exister
        {
            Console.WriteLine("⚠ Animal introuvable.");
            Saisie.Pause();
            return;
        }

        // 2) Un animal décédé ne peut pas être placé en famille d'accueil.
        if (animal.DateDeces.HasValue)
        {
            Console.WriteLine("⚠ Cet animal est décédé : impossible de l'envoyer en famille d'accueil.");
            Saisie.Pause();
            return;
        }

        // 3) Un animal ne peut pas avoir deux accueils en cours simultanément.
        if (_dao.ADejaUnAccueilEnCours(idAnimal))
        {
            Console.WriteLine("⚠ Cet animal a déjà un accueil en cours.");
            Console.WriteLine("  Terminez d'abord l'accueil actuel (date de fin) avant d'en créer un nouveau.");
            Saisie.Pause();
            return;
        }

        // 4) La famille (personne de contact) doit exister.
        int idContact = Saisie.LireEntier("idContact (famille d'accueil)");
        if (_contactDAO.Consulter(idContact) == null)
        {
            Console.WriteLine("⚠ Personne de contact introuvable.");
            Saisie.Pause();
            return;
        }

        // Construction de l'objet. La date de fin est optionnelle (accueil en cours).
        var f = new FamilleAccueil
        {
            IdAnimal  = idAnimal,
            IdContact = idContact,
            DateDebut = Saisie.LireDate("Date de début"),
            DateFin   = Saisie.LireDateOptionnelle("Date de fin")
        };

        // 5) Si une date de fin est donnée, elle doit être après le début.
        if (f.DateFin.HasValue && f.DateFin.Value < f.DateDebut)
        {
            Console.WriteLine("⚠ La date de fin doit être ≥ date de début.");
            Saisie.Pause();
            return;
        }

        // 6) La date de début ne peut pas précéder la naissance de l'animal.
        if (animal.DateNaissance.HasValue && f.DateDebut.Date < animal.DateNaissance.Value.Date)
        {
            Console.WriteLine("⚠ La date de début est antérieure à la date de naissance de l'animal.");
            Saisie.Pause();
            return;
        }

        // 7) L'accueil ne doit pas chevaucher une autre période du même animal
        //    (vérification déléguée au DAO via une requête SQL).
        if (_dao.AUnAccueilQuiChevauche(idAnimal, f.DateDebut, f.DateFin))
        {
            Console.WriteLine("⚠ Cet animal a déjà un accueil sur une période qui chevauche celle-ci.");
            Saisie.Pause();
            return;
        }

        // Toutes les règles sont respectées -> insertion.
        int id = _dao.Ajouter(f);
        Console.WriteLine($"✓ Accueil créé : id {id}");
        Saisie.Pause();
    }

    // Liste l'historique d'accueils d'un animal donné.
    private void ListerParAnimal()
    {
        Saisie.Titre("FAMILLES D'ACCUEIL D'UN ANIMAL");
        string idAnimal = Saisie.LireTexte("idAnimal");
        var liste = _dao.ListerParAnimal(idAnimal);
        if (liste.Count == 0) Console.WriteLine("(aucune famille d'accueil)");
        foreach (var f in liste) Console.WriteLine("  - " + f); // ToString() de FamilleAccueil
        Saisie.Pause();
    }

    // Liste tous les animaux accueillis par une famille donnée.
    private void ListerParFamille()
    {
        Saisie.Titre("ANIMAUX ACCUEILLIS PAR UNE FAMILLE");
        int idContact = Saisie.LireEntier("idContact");
        var liste = _dao.ListerParFamille(idContact);
        if (liste.Count == 0) Console.WriteLine("(aucun animal accueilli)");
        foreach (var f in liste)
        {
            // Affichage personnalisé (différent du ToString) avec le nom de l'animal.
            string fin = f.DateFin.HasValue ? f.DateFin.Value.ToString("dd/MM/yyyy") : "en cours";
            Console.WriteLine($"  - {f.DateDebut:dd/MM/yyyy} → {fin} : {f.IdAnimal} ({f.NomAnimal})");
        }
        Saisie.Pause();
    }
}
