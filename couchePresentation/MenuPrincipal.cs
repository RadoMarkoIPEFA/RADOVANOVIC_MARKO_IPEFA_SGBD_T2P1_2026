// ============================================================================
//  MenuPrincipal.cs  —  COUCHE PRÉSENTATION
//  Le menu de plus haut niveau. Il affiche les grandes catégories et, selon le
//  choix, lance le sous-menu correspondant. Tous les sous-menus suivent le même
//  modèle : une boucle while + un switch + un try/catch.
// ============================================================================

namespace RefugeAnimaux.couchePresentation;

/// <summary>
/// Menu principal — point d'entrée de la présentation.
/// </summary>
public class MenuPrincipal
{
    public void Afficher()
    {
        // "quitter" contrôle la boucle : tant qu'il est faux, on réaffiche le menu.
        bool quitter = false;
        while (!quitter) // !quitter = "tant que NON quitter"
        {
            // --- Affichage du menu ---
            Console.WriteLine();
            Console.WriteLine("====================================");
            Console.WriteLine("  REFUGE D'ANIMAUX");
            Console.WriteLine("====================================");
            Console.WriteLine("  1. Personnes de contact");
            Console.WriteLine("  2. Animaux");
            Console.WriteLine("  3. Familles d'accueil");
            Console.WriteLine("  4. Adoptions");
            Console.WriteLine("  5. Vaccins / Vaccinations");
            Console.WriteLine("  0. Quitter");

            // Lecture du choix, bornée entre 0 et 5 (Saisie refuse tout le reste).
            int choix = Saisie.LireEntier("Choix", 0, 5);

            // try/catch : si une erreur survient dans un sous-menu (ex. base
            // injoignable), on ne plante pas le programme : on l'attrape ici,
            // on affiche un message clair, et on revient au menu.
            try
            {
                // switch : aiguille vers le bon sous-menu selon le numéro saisi.
                // "new MenuXxx().Afficher()" crée le sous-menu et lance sa boucle.
                switch (choix)
                {
                    case 1: new MenuContact().Afficher();  break;
                    case 2: new MenuAnimal().Afficher();   break;
                    case 3: new MenuAccueil().Afficher();  break;
                    case 4: new MenuAdoption().Afficher(); break;
                    case 5: new MenuVaccin().Afficher();   break;
                    case 0: quitter = true; break; // sort de la boucle while
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                // GestionErreurs.Traduire transforme l'erreur technique en message lisible.
                Console.WriteLine("⚠ Erreur : " + GestionErreurs.Traduire(ex));
                Saisie.Pause();
            }
        }
        Console.WriteLine("Au revoir.");
    }
}
