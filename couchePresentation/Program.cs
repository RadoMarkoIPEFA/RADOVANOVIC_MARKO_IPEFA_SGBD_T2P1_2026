// ============================================================================
//  Program.cs  —  COUCHE PRÉSENTATION
//  POINT D'ENTRÉE du programme : la méthode Main() est exécutée en premier
//  quand on lance l'application. Son rôle est minimal : préparer la console
//  puis afficher le menu principal.
// ============================================================================

namespace RefugeAnimaux.couchePresentation;

// "internal" = visible uniquement dans ce projet (suffisant pour un point d'entrée).
internal class Program
{
    // Main = LA méthode lancée au démarrage. C'est par ici que tout commence.
    static void Main()
    {
        // On force l'encodage UTF-8 pour que les accents et symboles (é, ✓, ⚠, →)
        // s'affichent correctement dans la console.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var menu = new MenuPrincipal(); // on crée le menu principal
        menu.Afficher();                // et on le lance (boucle jusqu'à "Quitter")
    }
}
