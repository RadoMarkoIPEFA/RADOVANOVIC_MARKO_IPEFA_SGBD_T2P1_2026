// ============================================================================
//  MenuVaccin.cs  —  COUCHE PRÉSENTATION
//  Sous-menu vaccins/vaccinations. Distinction importante :
//    - VACCIN      = le CATALOGUE (la liste des vaccins existants)
//    - VACCINATION = un vaccin appliqué à un animal précis, à une date donnée
// ============================================================================

using RefugeAnimaux.coucheAccesBD;
using RefugeAnimaux.classesMetier;

namespace RefugeAnimaux.couchePresentation;

public class MenuVaccin
{
    private readonly VaccinDAO _vaccinDAO = new();             // catalogue
    private readonly VaccinationDAO _vaccinationDAO = new();   // vaccinations
    private readonly AnimalDAO _animalDAO = new();             // pour vérifier l'animal

    public void Afficher()
    {
        bool retour = false;
        while (!retour)
        {
            Console.WriteLine();
            Console.WriteLine("--- VACCINS / VACCINATIONS ---");
            Console.WriteLine("  1. Ajouter un vaccin au catalogue");
            Console.WriteLine("  2. Lister les vaccins du catalogue");
            Console.WriteLine("  3. Supprimer un vaccin du catalogue");
            Console.WriteLine("  4. Ajouter une vaccination à un animal");
            Console.WriteLine("  5. Lister les vaccinations d'un animal");
            Console.WriteLine("  0. Retour");

            int c = Saisie.LireEntier("Choix", 0, 5);
            try
            {
                switch (c)
                {
                    case 1: AjouterVaccin(); break;
                    case 2: ListerVaccins(); break;
                    case 3: SupprimerVaccin(); break;
                    case 4: AjouterVaccination(); break;
                    case 5: ListerVaccinations(); break;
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

    // ---- Gestion du CATALOGUE ----

    private void AjouterVaccin()
    {
        Saisie.Titre("AJOUTER UN VACCIN");
        string nom = Saisie.LireTexte("Nom du vaccin");
        int id = _vaccinDAO.Ajouter(nom); // ajoute (ou récupère si déjà présent)
        Console.WriteLine($"✓ Vaccin enregistré : id {id}");
        Saisie.Pause();
    }

    private void ListerVaccins()
    {
        Saisie.Titre("CATALOGUE DES VACCINS");
        var liste = _vaccinDAO.ListerTous();
        if (liste.Count == 0) Console.WriteLine("(aucun vaccin)");
        foreach (var v in liste) Console.WriteLine("  - " + v);
        Saisie.Pause();
    }

    private void SupprimerVaccin()
    {
        Saisie.Titre("SUPPRIMER UN VACCIN DU CATALOGUE");
        var vaccins = _vaccinDAO.ListerTous();
        // On fait choisir le vaccin à supprimer dans la liste.
        int idx = Saisie.ChoisirDansListe("Vaccins", vaccins, v => v.NomVaccin);
        if (idx < 0) { Saisie.Pause(); return; } // catalogue vide
        if (!Saisie.LireBool($"Confirmer la suppression de \"{vaccins[idx].NomVaccin}\" ?")) return;
        // try/catch : si le vaccin est encore utilisé par une vaccination,
        // la base refuse la suppression (clé étrangère) -> message dédié.
        try
        {
            bool ok = _vaccinDAO.Supprimer(vaccins[idx].IdVaccin);
            Console.WriteLine(ok ? "✓ Vaccin supprimé du catalogue" : "⚠ Vaccin introuvable");
        }
        catch (Exception ex)
        {
            Console.WriteLine("⚠ Suppression impossible : " + GestionErreurs.Traduire(ex));
            Console.WriteLine("  (le vaccin est encore utilisé par une vaccination existante)");
        }
        Saisie.Pause();
    }

    // ---- Gestion des VACCINATIONS (liées à un animal) ----

    private void AjouterVaccination()
    {
        Saisie.Titre("AJOUTER UNE VACCINATION");
        string idAnimal = Saisie.LireTexte("idAnimal");
        var animal = _animalDAO.Consulter(idAnimal);
        if (animal == null) // l'animal doit exister
        {
            Console.WriteLine("⚠ Animal introuvable.");
            Saisie.Pause();
            return;
        }

        // On a besoin d'au moins un vaccin au catalogue pour pouvoir en choisir un.
        var vaccins = _vaccinDAO.ListerTous();
        if (vaccins.Count == 0)
        {
            Console.WriteLine("⚠ Aucun vaccin au catalogue. Ajoutez-en d'abord un.");
            Saisie.Pause();
            return;
        }
        int idx = Saisie.ChoisirDansListe("Vaccin", vaccins, v => v.NomVaccin);
        if (idx < 0) { Saisie.Pause(); return; }

        DateTime dateVaccin = Saisie.LireDate("Date du vaccin");

        // Vérification : un vaccin ne peut pas être daté avant la naissance de l'animal.
        if (animal.DateNaissance.HasValue && dateVaccin.Date < animal.DateNaissance.Value.Date)
        {
            Console.WriteLine("⚠ La date du vaccin est antérieure à la date de naissance de l'animal.");
            Saisie.Pause();
            return;
        }

        // Construction de la vaccination et insertion.
        var v = new Vaccination
        {
            IdAnimal   = idAnimal,
            IdVaccin   = vaccins[idx].IdVaccin,
            DateVaccin = dateVaccin,
            Fait       = Saisie.LireBool("Vaccin effectué ?") // fait ou seulement prévu
        };
        int id = _vaccinationDAO.Ajouter(v);
        Console.WriteLine($"✓ Vaccination enregistrée : id {id}");
        Saisie.Pause();
    }

    private void ListerVaccinations()
    {
        Saisie.Titre("VACCINATIONS D'UN ANIMAL");
        string idAnimal = Saisie.LireTexte("idAnimal");
        var liste = _vaccinationDAO.ListerParAnimal(idAnimal);
        if (liste.Count == 0) Console.WriteLine("(aucune vaccination)");
        foreach (var v in liste) Console.WriteLine("  - " + v); // ToString() de Vaccination
        Saisie.Pause();
    }
}
