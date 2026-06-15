// ============================================================================
//  MenuAnimal.cs  —  COUCHE PRÉSENTATION
//  Sous-menu le plus riche : gestion complète des animaux (ajout, consultation,
//  listes, infos complémentaires, sortie, suppression).
//
//  Rôle d'un menu : DIALOGUER avec l'utilisateur (lire des saisies, afficher
//  des résultats) et APPELER les DAO pour lire/écrire en base. Le menu contient
//  aussi les VÉRIFICATIONS de cohérence métier (dates logiques, etc.).
// ============================================================================

using RefugeAnimaux.coucheAccesBD;   // accès aux DAO
using RefugeAnimaux.classesMetier;   // accès aux classes métier et aux enums

namespace RefugeAnimaux.couchePresentation;

public class MenuAnimal
{
    // Le menu garde une instance de chaque DAO dont il a besoin.
    // "readonly" = la référence est fixée une fois pour toutes (créée ici).
    // "_nom" (underscore) est une convention pour les champs privés.
    private readonly AnimalDAO _animalDAO = new();
    private readonly MotifEntreeDAO _motifDAO = new();
    private readonly PersonneContactDAO _contactDAO = new();
    private readonly CompatibiliteDAO _compatDAO = new();
    private readonly SortieDAO _sortieDAO = new();
    private readonly MotifSortieDAO _motifSortieDAO = new();

    // Boucle d'affichage du sous-menu (même modèle que MenuPrincipal).
    public void Afficher()
    {
        bool retour = false;
        while (!retour)
        {
            Console.WriteLine();
            Console.WriteLine("--- ANIMAUX ---");
            Console.WriteLine("  1. Ajouter un animal (avec entrée au refuge)");
            Console.WriteLine("  2. Consulter un animal");
            Console.WriteLine("  3. Lister les animaux présents au refuge");
            Console.WriteLine("  4. Lister tous les animaux (historique)");
            Console.WriteLine("  5. Ajouter une information (compat / desc / particularité / couleur)");
            Console.WriteLine("  6. Supprimer une information (compat / desc / particularité / couleur)");
            Console.WriteLine("  7. Enregistrer une sortie du refuge");
            Console.WriteLine("  8. Supprimer un animal");
            Console.WriteLine("  0. Retour");

            int choix = Saisie.LireEntier("Choix", 0, 8);
            try
            {
                // Chaque cas délègue à une méthode privée dédiée (code plus lisible).
                switch (choix)
                {
                    case 1: Ajouter(); break;
                    case 2: Consulter(); break;
                    case 3: ListerAuRefuge(); break;
                    case 4: ListerTous(); break;
                    case 5: AjouterInformation(); break;
                    case 6: SupprimerInformation(); break;
                    case 7: EnregistrerSortie(); break;
                    case 8: Supprimer(); break;
                    case 0: retour = true; break; // revient au menu principal
                }
            }
            catch (Exception ex)
            {
                // Filet de sécurité : toute erreur est affichée proprement.
                Console.WriteLine("⚠ Erreur : " + GestionErreurs.Traduire(ex));
                Saisie.Pause();
            }
        }
    }

    // -------- AJOUT / CONSULTATION / SUPPRESSION ANIMAL --------

    private void Ajouter()
    {
        Saisie.Titre("AJOUTER UN ANIMAL");

        // La date d'entrée est demandée d'abord : elle sert à générer l'identifiant.
        DateTime dateEntree = Saisie.LireDate("Date d'entrée au refuge");
        if (dateEntree.Date > DateTime.Today)
        {
            AfficherErreurCreation("la date d'entrée au refuge ne peut pas être dans le futur.");
            return;
        }

        // Construction de l'objet métier à partir des saisies utilisateur.
        var animal = new Animal
        {
            // L'id est calculé par le DAO (date + numéro d'ordre).
            IdAnimal       = _animalDAO.GenererIdAnimal(dateEntree),
            Nom            = Saisie.LireTexteMin("Nom", 2),
            Type           = LireTypeAnimal(), // helper local : redemande tant que invalide
            Sexe           = LireSexe(),
            DateNaissance  = Saisie.LireDateOptionnelle("Date de naissance")
        };

        if (animal.DateNaissance.HasValue)
        {
            if (animal.DateNaissance.Value.Date > DateTime.Today)
            {
                AfficherErreurCreation("la date de naissance ne peut pas être dans le futur.");
                return;
            }

            if (dateEntree.Date < animal.DateNaissance.Value.Date)
            {
                AfficherErreurCreation("la date d'entrée au refuge est antérieure à la date de naissance.");
                return;
            }
        }

        animal.Sterilise = Saisie.LireBool("Stérilisé ?");

        // On ne demande la date de stérilisation que si l'animal est stérilisé.
        if (animal.Sterilise)
        {
            var dateSterilisation = Saisie.LireDateOuMoisAnnee("Date de stérilisation");
            animal.DateSterilisation = dateSterilisation.Date;

            if (DateSterilisationDansFutur(dateSterilisation.Date, dateSterilisation.MoisAnneeSeulement))
            {
                AfficherErreurCreation("la date de stérilisation ne peut pas être dans le futur.");
                return;
            }

            if (animal.DateNaissance.HasValue && DateSterilisationAvantNaissance(
                    dateSterilisation.Date,
                    dateSterilisation.MoisAnneeSeulement,
                    animal.DateNaissance.Value))
            {
                AfficherErreurCreation("la date de stérilisation est antérieure à la date de naissance.");
                return;
            }
        }

        animal.Description = Saisie.LireTexteOptionnel("Description");
        animal.Particularites = Saisie.LireTexteOptionnel("Particularités");

        // --- Vérifications de cohérence des dates ---
        // VerifierDatesAnimal renvoie null si tout est bon, sinon un message d'erreur.
        string? erreur = VerifierDatesAnimal(animal, dateEntree);
        if (erreur != null)
        {
            Console.WriteLine("⚠ Données incohérentes : " + erreur);
            Console.WriteLine("  L'animal n'a pas été créé.");
            Saisie.Pause();
            return; // on abandonne l'ajout
        }

        // Saisie des couleurs : on lit ligne par ligne jusqu'à une ligne vide.
        Console.WriteLine("Couleurs (une par ligne, ligne vide pour terminer) :");
        while (true)
        {
            Console.Write("  > ");
            var c = (Console.ReadLine() ?? "").Trim();
            if (c.Length == 0) break;      // ligne vide -> on arrête
            if (c.Any(char.IsDigit))
            {
                Console.WriteLine("  ⚠ une couleur ne peut pas contenir de chiffre.");
                continue;
            }
            animal.Couleurs.Add(c);        // sinon on ajoute la couleur à la liste
        }

        // Choix du motif d'entrée dans la liste venant de la base.
        var motifs = _motifDAO.ListerTous();
        int idxM = Saisie.ChoisirDansListe("Motif d'entrée", motifs, m => m.Libelle);
        if (idxM < 0) { Console.WriteLine("⚠ Pas de motif d'entrée."); return; }

        // Personne de contact facultative : si l'id saisi n'existe pas, on l'ignore.
        int? idContact = Saisie.LireEntierOptionnel("Id de la personne de contact");
        if (idContact.HasValue && _contactDAO.Consulter(idContact.Value) == null)
        {
            Console.WriteLine($"⚠ Aucun contact avec id {idContact} — entrée sans contact.");
            idContact = null;
        }

        // Tout est validé : le DAO insère animal + couleurs + entrée (transaction).
        _animalDAO.Ajouter(animal, dateEntree, motifs[idxM].IdMotifEntree, idContact);
        Console.WriteLine($"✓ Animal créé : {animal.IdAnimal}");
        Saisie.Pause();
    }

    private void Consulter()
    {
        Saisie.Titre("CONSULTER UN ANIMAL");
        string id = Saisie.LireTexte("idAnimal");
        var animal = _animalDAO.Consulter(id);
        // Si le DAO renvoie null, l'animal n'existe pas.
        if (animal == null) { Console.WriteLine("⚠ Animal introuvable."); Saisie.Pause(); return; }
        Console.WriteLine();
        Console.WriteLine(animal); // appelle le ToString() de Animal (fiche détaillée)

        // On affiche aussi ses compatibilités s'il en a.
        var compats = _compatDAO.ListerParAnimal(id);
        if (compats.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Compatibilités :");
            foreach (var c in compats) Console.WriteLine("  - " + c);
        }
        Saisie.Pause();
    }

    private void ListerAuRefuge()
    {
        Saisie.Titre("ANIMAUX PRÉSENTS AU REFUGE");
        var liste = _animalDAO.ListerAuRefuge(); // requête "présents" (logique entrée/sortie)
        if (liste.Count == 0) Console.WriteLine("(aucun animal actuellement au refuge)");
        AfficherListe(liste);
        Saisie.Pause();
    }

    private void ListerTous()
    {
        Saisie.Titre("HISTORIQUE COMPLET");
        var liste = _animalDAO.ListerTous(); // tous les animaux jamais enregistrés
        if (liste.Count == 0) Console.WriteLine("(aucun animal enregistré)");
        AfficherListe(liste);
        Saisie.Pause();
    }

    // Affichage compact d'une liste d'animaux (une ligne par animal).
    private static void AfficherListe(List<Animal> liste)
    {
        foreach (var a in liste)
        {
            // Couleurs ajoutées seulement s'il y en a.
            string couleurs = a.Couleurs.Count == 0 ? "" : " - " + string.Join(",", a.Couleurs);
            Console.WriteLine($"  [{a.IdAnimal}] {a.Nom} ({a.Type}, {a.Sexe}){couleurs}");
        }
    }

    private void Supprimer()
    {
        Saisie.Titre("SUPPRIMER UN ANIMAL");
        string id = Saisie.LireTexte("idAnimal");
        // Double sécurité : on demande confirmation avant de supprimer.
        if (!Saisie.LireBool($"Confirmer la suppression de {id} (cascade) ?")) return;
        bool ok = _animalDAO.Supprimer(id);
        // Opérateur ternaire : affiche un message selon la réussite.
        Console.WriteLine(ok ? "✓ Animal supprimé" : "⚠ Animal introuvable");
        Saisie.Pause();
    }

    // -------- AJOUTER UNE INFORMATION --------
    // Petit sous-menu qui aiguille vers le bon type d'info à ajouter.

    private void AjouterInformation()
    {
        Saisie.Titre("AJOUTER UNE INFORMATION");
        Console.WriteLine("  1. Compatibilité");
        Console.WriteLine("  2. Description");
        Console.WriteLine("  3. Particularités");
        Console.WriteLine("  4. Couleur");
        Console.WriteLine("  0. Annuler");
        int c = Saisie.LireEntier("Choix", 0, 4);
        switch (c)
        {
            case 1: AjouterCompatibilite();  break;
            case 2: AjouterDescription();    break;
            case 3: AjouterParticularites(); break;
            case 4: AjouterCouleur();        break;
        }
    }

    private void AjouterCompatibilite()
    {
        string id = Saisie.LireTexte("idAnimal");
        // On vérifie que l'animal existe avant d'ajouter une info qui le concerne.
        if (_animalDAO.Consulter(id) == null) { Console.WriteLine("⚠ Animal introuvable."); Saisie.Pause(); return; }
        var c = new Compatibilite
        {
            IdAnimal    = id,
            Type        = LireTypeCompat(),
            Valeur      = LireValeurCompat(),
            Description = Saisie.LireTexteOptionnel("Description")
        };
        int idCompat = _compatDAO.Ajouter(c);
        Console.WriteLine($"✓ Compatibilité créée : id {idCompat}");
        Saisie.Pause();
    }

    private void AjouterDescription()
    {
        string id = Saisie.LireTexte("idAnimal");
        if (_animalDAO.Consulter(id) == null) { Console.WriteLine("⚠ Animal introuvable."); Saisie.Pause(); return; }
        string d = Saisie.LireTexte("Description");
        // 2e paramètre = description, 3e = null -> ne touche pas aux particularités.
        _animalDAO.ModifierDescription(id, d, null);
        Console.WriteLine("✓ Description enregistrée");
        Saisie.Pause();
    }

    private void AjouterParticularites()
    {
        string id = Saisie.LireTexte("idAnimal");
        if (_animalDAO.Consulter(id) == null) { Console.WriteLine("⚠ Animal introuvable."); Saisie.Pause(); return; }
        string p = Saisie.LireTexte("Particularités");
        // Ici on passe null pour la description et la valeur pour les particularités.
        _animalDAO.ModifierDescription(id, null, p);
        Console.WriteLine("✓ Particularités enregistrées");
        Saisie.Pause();
    }

    private void AjouterCouleur()
    {
        string id = Saisie.LireTexte("idAnimal");
        if (_animalDAO.Consulter(id) == null) { Console.WriteLine("⚠ Animal introuvable."); Saisie.Pause(); return; }
        string c = Saisie.LireTexte("Couleur");
        _animalDAO.AjouterCouleur(id, c);
        Console.WriteLine("✓ Couleur ajoutée");
        Saisie.Pause();
    }

    // -------- SUPPRIMER UNE INFORMATION --------
    // Même principe que l'ajout, en sens inverse.

    private void SupprimerInformation()
    {
        Saisie.Titre("SUPPRIMER UNE INFORMATION");
        Console.WriteLine("  1. Compatibilité");
        Console.WriteLine("  2. Description");
        Console.WriteLine("  3. Particularités");
        Console.WriteLine("  4. Couleur");
        Console.WriteLine("  0. Annuler");
        int c = Saisie.LireEntier("Choix", 0, 4);
        switch (c)
        {
            case 1: SupprimerCompatibilite();   break;
            case 2: SupprimerDescription();     break;
            case 3: SupprimerParticularites();  break;
            case 4: SupprimerCouleur();         break;
        }
    }

    private void SupprimerCompatibilite()
    {
        string id = Saisie.LireTexte("idAnimal");
        var compats = _compatDAO.ListerParAnimal(id);
        // On affiche la liste des compatibilités existantes et on en fait choisir une.
        int idx = Saisie.ChoisirDansListe("Compatibilités existantes", compats, c => c.ToString());
        if (idx < 0) { Saisie.Pause(); return; } // liste vide -> rien à supprimer
        bool ok = _compatDAO.Supprimer(compats[idx].IdCompat);
        Console.WriteLine(ok ? "✓ Supprimée" : "⚠ Échec");
        Saisie.Pause();
    }

    private void SupprimerDescription()
    {
        string id = Saisie.LireTexte("idAnimal");
        if (_animalDAO.Consulter(id) == null) { Console.WriteLine("⚠ Animal introuvable."); Saisie.Pause(); return; }
        bool ok = _animalDAO.EffacerDescription(id); // met le champ à NULL
        Console.WriteLine(ok ? "✓ Description effacée" : "⚠ Échec");
        Saisie.Pause();
    }

    private void SupprimerParticularites()
    {
        string id = Saisie.LireTexte("idAnimal");
        if (_animalDAO.Consulter(id) == null) { Console.WriteLine("⚠ Animal introuvable."); Saisie.Pause(); return; }
        bool ok = _animalDAO.EffacerParticularites(id);
        Console.WriteLine(ok ? "✓ Particularités effacées" : "⚠ Échec");
        Saisie.Pause();
    }

    private void SupprimerCouleur()
    {
        string id = Saisie.LireTexte("idAnimal");
        var animal = _animalDAO.Consulter(id);
        if (animal == null) { Console.WriteLine("⚠ Animal introuvable."); Saisie.Pause(); return; }
        // On fait choisir parmi les couleurs réellement enregistrées. "c => c"
        // = la couleur s'affiche telle quelle (c'est déjà une chaîne).
        int idx = Saisie.ChoisirDansListe("Couleurs", animal.Couleurs, c => c);
        if (idx < 0) { Saisie.Pause(); return; }
        _animalDAO.SupprimerCouleur(id, animal.Couleurs[idx]);
        Console.WriteLine("✓ Couleur supprimée");
        Saisie.Pause();
    }

    // -------- SORTIE --------

    private void EnregistrerSortie()
    {
        Saisie.Titre("ENREGISTRER UNE SORTIE");
        string id = Saisie.LireTexte("idAnimal");
        var animal = _animalDAO.Consulter(id);
        if (animal == null) { Console.WriteLine("⚠ Animal introuvable."); Saisie.Pause(); return; }

        DateTime date = Saisie.LireDate("Date de sortie");

        // --- Vérifications de cohérence ---
        // On enchaîne plusieurs contrôles ; au premier qui échoue, on abandonne.
        if (date.Date > DateTime.Today) // pas de sortie dans le futur
        {
            Console.WriteLine("⚠ La date de sortie ne peut pas être dans le futur.");
            Saisie.Pause(); return;
        }
        var dateEntree = animal.DateEntreeRefuge(); // déduite de l'identifiant
        if (dateEntree.HasValue && date.Date < dateEntree.Value.Date) // pas avant l'entrée
        {
            Console.WriteLine($"⚠ La date de sortie ({date:dd/MM/yyyy}) est antérieure à " +
                              $"la date d'entrée au refuge ({dateEntree:dd/MM/yyyy}).");
            Saisie.Pause(); return;
        }
        if (animal.DateNaissance.HasValue && date.Date < animal.DateNaissance.Value.Date) // pas avant la naissance
        {
            Console.WriteLine("⚠ La date de sortie est antérieure à la date de naissance de l'animal.");
            Saisie.Pause(); return;
        }
        if (animal.DateDeces.HasValue && date.Date < animal.DateDeces.Value.Date) // pas avant le décès enregistré
        {
            Console.WriteLine("⚠ La date de sortie est antérieure à la date de décès enregistrée.");
            Saisie.Pause(); return;
        }

        // Motif de sortie (liste venant de la base).
        var motifs = _motifSortieDAO.ListerTous();
        int idxM = Saisie.ChoisirDansListe("Motif de sortie", motifs, m => m.Libelle);
        if (idxM < 0) { Saisie.Pause(); return; }

        // Contact facultatif (qui récupère l'animal) — ignoré s'il n'existe pas.
        int? idContact = Saisie.LireEntierOptionnel("Id de la personne de contact");
        if (idContact.HasValue && _contactDAO.Consulter(idContact.Value) == null)
        {
            Console.WriteLine($"⚠ Aucun contact avec id {idContact} — sortie sans contact.");
            idContact = null;
        }

        // Construction de l'objet Sortie puis insertion.
        var sortie = new Sortie
        {
            DateSortie    = date,
            IdAnimal      = id,
            IdMotifSortie = motifs[idxM].IdMotifSortie,
            IdContact     = idContact
        };
        int idSortie = _sortieDAO.Ajouter(sortie);
        Console.WriteLine($"✓ Sortie enregistrée : id {idSortie}");
        Saisie.Pause();
    }

    // -------- vérifications de cohérence --------

    private static void AfficherErreurCreation(string message)
    {
        Console.WriteLine("⚠ Données incohérentes : " + message);
        Console.WriteLine("  L'animal n'a pas été créé.");
        Saisie.Pause();
    }

    /// <summary>
    /// Vérifie la cohérence des dates d'un animal. Retourne null si tout est correct,
    /// sinon un message décrivant la première incohérence trouvée.
    /// </summary>
    // Cette méthode regroupe les règles "logiques" sur les dates. Elle renvoie
    // un texte d'erreur (ou null) plutôt que d'afficher elle-même : l'appelant
    // décide quoi en faire. C'est plus propre et réutilisable.
    private static string? VerifierDatesAnimal(Animal animal, DateTime dateEntree)
    {
        DateTime today = DateTime.Today;

        if (animal.DateNaissance.HasValue)
        {
            if (animal.DateNaissance.Value.Date > today)
                return "la date de naissance ne peut pas être dans le futur.";
            if (dateEntree.Date < animal.DateNaissance.Value.Date)
                return "la date d'entrée au refuge est antérieure à la date de naissance.";
        }

        if (dateEntree.Date > today)
            return "la date d'entrée au refuge ne peut pas être dans le futur.";

        if (animal.Sterilise && animal.DateSterilisation.HasValue)
        {
            if (animal.DateSterilisation.Value.Date > today)
                return "la date de stérilisation ne peut pas être dans le futur.";
            if (animal.DateNaissance.HasValue &&
                animal.DateSterilisation.Value.Date < animal.DateNaissance.Value.Date)
                return "la date de stérilisation est antérieure à la date de naissance.";
        }

        return null; // aucune incohérence trouvée
    }

    private static bool DateSterilisationDansFutur(DateTime dateSterilisation, bool moisAnneeSeulement)
    {
        DateTime today = DateTime.Today;
        return moisAnneeSeulement
            ? dateSterilisation.Year > today.Year ||
              (dateSterilisation.Year == today.Year && dateSterilisation.Month > today.Month)
            : dateSterilisation.Date > today;
    }

    private static bool DateSterilisationAvantNaissance(
        DateTime dateSterilisation,
        bool moisAnneeSeulement,
        DateTime dateNaissance)
    {
        return moisAnneeSeulement
            ? dateSterilisation.Year < dateNaissance.Year ||
              (dateSterilisation.Year == dateNaissance.Year && dateSterilisation.Month < dateNaissance.Month)
            : dateSterilisation.Date < dateNaissance.Date;
    }

    // -------- helpers --------
    // Lectures spécialisées qui convertissent une saisie texte en enum.
    // Elles rebouclent en cas de saisie invalide (try/catch sur la conversion).

    private static TypeAnimal LireTypeAnimal()
    {
        while (true)
        {
            Console.Write("Type (chat/chien) : ");
            var s = (Console.ReadLine() ?? "").Trim();
            // Si ToTypeAnimal lève une exception (texte invalide), on l'attrape
            // et on redemande au lieu de planter.
            try { return EnumsConversion.ToTypeAnimal(s); }
            catch { Console.WriteLine("  ⚠ chat ou chien"); }
        }
    }

    private static Sexe LireSexe()
    {
        while (true)
        {
            Console.Write("Sexe (M/F) : ");
            var s = (Console.ReadLine() ?? "").Trim();
            try { return EnumsConversion.ToSexe(s); }
            catch { Console.WriteLine("  ⚠ M ou F"); }
        }
    }

    private static TypeCompatibilite LireTypeCompat()
    {
        Console.WriteLine("Types : chat / chien / jeune enfant / enfant / jardin / poney");
        while (true)
        {
            Console.Write("Type : ");
            var s = (Console.ReadLine() ?? "").Trim();
            try { return EnumsConversion.ToTypeCompatibilite(s); }
            catch { Console.WriteLine("  ⚠ valeur invalide"); }
        }
    }

    private static ValeurCompatibilite LireValeurCompat()
    {
        while (true)
        {
            Console.Write("Valeur (oui/non) : ");
            var s = (Console.ReadLine() ?? "").Trim();
            try { return EnumsConversion.ToValeurCompatibilite(s); }
            catch { Console.WriteLine("  ⚠ valeur invalide"); }
        }
    }
}
