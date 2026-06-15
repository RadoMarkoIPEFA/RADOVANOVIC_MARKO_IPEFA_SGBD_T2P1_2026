// ============================================================================
//  MenuContact.cs - COUCHE PRESENTATION
// ============================================================================

using RefugeAnimaux.coucheAccesBD;
using RefugeAnimaux.classesMetier;
using System.Text.RegularExpressions;

namespace RefugeAnimaux.couchePresentation;

public class MenuContact
{
    private readonly PersonneContactDAO _dao = new();
    private static readonly Regex RegistreNationalRegex = new(@"^[0-9]{2}\.[0-9]{2}\.[0-9]{2}-[0-9]{3}\.[0-9]{2}$");
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    public void Afficher()
    {
        bool retour = false;
        while (!retour)
        {
            Console.WriteLine();
            Console.WriteLine("--- PERSONNES DE CONTACT ---");
            Console.WriteLine("  1. Ajouter");
            Console.WriteLine("  2. Consulter");
            Console.WriteLine("  3. Lister");
            Console.WriteLine("  4. Modifier");
            Console.WriteLine("  5. Supprimer");
            Console.WriteLine("  0. Retour");

            int c = Saisie.LireEntier("Choix", 0, 5);
            try
            {
                switch (c)
                {
                    case 1: Ajouter(); break;
                    case 2: Consulter(); break;
                    case 3: Lister(); break;
                    case 4: Modifier(); break;
                    case 5: Supprimer(); break;
                    case 0: retour = true; break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + GestionErreurs.Traduire(ex));
                Saisie.Pause();
            }
        }
    }

    private void Ajouter()
    {
        Saisie.Titre("AJOUTER UNE PERSONNE DE CONTACT");
        var p = new PersonneContact();
        p.Nom = Saisie.LireTexte("Nom");
        p.Prenom = Saisie.LireTexte("Prenom");
        p.RegistreNational = LireRegistreNationalUnique();
        p.Rue = Saisie.LireTexteOptionnel("Rue");
        p.Cp = Saisie.LireTexteOptionnel("Code postal");
        p.Localite = Saisie.LireTexteOptionnel("Localite");

        Console.WriteLine("Au moins un moyen de contact est obligatoire : GSM, telephone ou email.");
        p.GSM = Saisie.LireTexteOptionnel("GSM");
        p.Telephone = Saisie.LireTexteOptionnel("Telephone");
        p.Email = LireEmailOptionnel();
        p.Roles = LireRoles();

        if (!VerifierContact(p)) { Saisie.Pause(); return; }

        int id = _dao.Ajouter(p);
        Console.WriteLine($"Contact cree avec id {id}");
        Saisie.Pause();
    }

    private void Consulter()
    {
        Saisie.Titre("CONSULTER UNE PERSONNE DE CONTACT");
        int id = Saisie.LireEntier("idContact");
        var p = _dao.Consulter(id);
        if (p == null) Console.WriteLine("Introuvable.");
        else { Console.WriteLine(); Console.WriteLine(p); }
        Saisie.Pause();
    }

    private void Lister()
    {
        Saisie.Titre("LISTE DES PERSONNES DE CONTACT");
        var liste = _dao.ListerTous();
        if (liste.Count == 0) Console.WriteLine("(aucun)");
        foreach (var p in liste)
        {
            var roles = p.Roles.Count == 0 ? "" : string.Join(", ", p.Roles.Select(r => r.ToDb()));
            Console.WriteLine($"  [{p.IdContact}] {p.Prenom} {p.Nom} - {roles} - {p.Email ?? ""}");
        }
        Saisie.Pause();
    }

    private void Modifier()
    {
        Saisie.Titre("MODIFIER UNE PERSONNE DE CONTACT");
        int id = Saisie.LireEntier("idContact");
        var p = _dao.Consulter(id);
        if (p == null) { Console.WriteLine("Introuvable."); Saisie.Pause(); return; }

        Console.WriteLine("(laissez vide pour conserver la valeur actuelle)");
        p.Nom              = LireOuConserver("Nom", p.Nom)!;
        p.Prenom           = LireOuConserver("Prenom", p.Prenom)!;
        p.RegistreNational = LireOuConserver("Registre national", p.RegistreNational);
        p.Rue              = LireOuConserver("Rue", p.Rue);
        p.Cp               = LireOuConserver("Code postal", p.Cp);
        p.Localite         = LireOuConserver("Localite", p.Localite);
        Console.WriteLine("Au moins un moyen de contact est obligatoire : GSM, telephone ou email.");
        p.GSM              = LireOuConserver("GSM", p.GSM);
        p.Telephone        = LireOuConserver("Telephone", p.Telephone);
        p.Email            = LireOuConserver("Email", p.Email);

        if (Saisie.LireBool("Modifier les roles ?"))
            p.Roles = LireRoles();

        if (!VerifierContact(p, p.IdContact)) { Saisie.Pause(); return; }

        bool ok = _dao.Modifier(p);
        Console.WriteLine(ok ? "Modifie" : "Echec");
        Saisie.Pause();
    }

    private void Supprimer()
    {
        Saisie.Titre("SUPPRIMER UNE PERSONNE DE CONTACT");
        int id = Saisie.LireEntier("idContact");
        if (!Saisie.LireBool($"Confirmer la suppression du contact {id} ?")) return;

        try
        {
            bool ok = _dao.Supprimer(id);
            Console.WriteLine(ok ? "Supprime" : "Introuvable");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Suppression impossible : " + GestionErreurs.Traduire(ex));
            Console.WriteLine("La personne est probablement referencee ailleurs.");
        }
        Saisie.Pause();
    }

    private static string? LireOuConserver(string libelle, string? valeurActuelle)
    {
        Console.Write($"{libelle} [{valeurActuelle ?? ""}] : ");
        var s = (Console.ReadLine() ?? "").Trim();
        return s.Length == 0 ? valeurActuelle : s;
    }

    private static List<TypeContact> LireRoles()
    {
        Console.WriteLine("Roles possibles : benevole / adoptant / candidat / famille_accueil");
        Console.WriteLine("Entrez un ou plusieurs roles separes par des virgules.");
        while (true)
        {
            Console.Write("Roles : ");
            var saisie = (Console.ReadLine() ?? "").Trim();
            if (saisie.Length == 0)
            {
                Console.WriteLine("  au moins un role est requis.");
                continue;
            }

            try
            {
                return saisie
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(EnumsConversion.ToTypeContact)
                    .Distinct()
                    .ToList();
            }
            catch
            {
                Console.WriteLine("  role invalide.");
            }
        }
    }

    private string? LireRegistreNationalUnique(int? idContactAExclure = null)
    {
        while (true)
        {
            string? registreNational = Saisie.LireTexteOptionnel("Registre national (yy.mm.dd-999.99)");
            if (string.IsNullOrWhiteSpace(registreNational)) return null;

            if (!RegistreNationalRegex.IsMatch(registreNational))
            {
                Console.WriteLine("  Format invalide. Exemple attendu : 99.12.31-123.45.");
                continue;
            }

            if (_dao.RegistreNationalExiste(registreNational, idContactAExclure))
            {
                Console.WriteLine("  Ce registre national est deja utilise par un autre contact.");
                continue;
            }

            return registreNational;
        }
    }

    private static string? LireEmailOptionnel()
    {
        while (true)
        {
            string? email = Saisie.LireTexteOptionnel("Email");
            if (string.IsNullOrWhiteSpace(email) || EmailRegex.IsMatch(email)) return email;
            Console.WriteLine("  Format email invalide. Exemple attendu : nom@example.com.");
        }
    }

    private bool VerifierContact(PersonneContact p, int? idContactAExclure = null)
    {
        if (p.Nom.Trim().Length < 2 || p.Prenom.Trim().Length < 2)
        {
            Console.WriteLine("Le nom et le prenom doivent contenir au moins 2 caracteres.");
            return false;
        }

        if (!string.IsNullOrWhiteSpace(p.RegistreNational))
        {
            if (!RegistreNationalRegex.IsMatch(p.RegistreNational))
            {
                Console.WriteLine("Le registre national doit respecter le format yy.mm.dd-999.99.");
                return false;
            }

            if (_dao.RegistreNationalExiste(p.RegistreNational, idContactAExclure))
            {
                Console.WriteLine("Ce registre national est deja utilise par un autre contact.");
                return false;
            }
        }

        if (!string.IsNullOrWhiteSpace(p.Email) && !EmailRegex.IsMatch(p.Email))
        {
            Console.WriteLine("L'email doit respecter un format valide, par exemple nom@example.com.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(p.GSM)
            && string.IsNullOrWhiteSpace(p.Telephone)
            && string.IsNullOrWhiteSpace(p.Email))
        {
            Console.WriteLine("Au moins un moyen de contact est obligatoire : GSM, telephone ou email.");
            return false;
        }

        return true;
    }
}
