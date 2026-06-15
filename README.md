# Refuge d'animaux - Application console

Projet C# / PostgreSQL pour le Travail 2 partie 1 du cours de Projet SGBD.

## Architecture

- `classesMetier/` : objets metier echanges entre les couches
- `coucheAccesBD/` : acces PostgreSQL via Npgsql et appels SQL
- `couchePresentation/` : menus console, saisies, affichages et validations

## Base de donnees

Creer une base PostgreSQL nommee `refuge_animaux`, puis executer les scripts dans cet ordre :

1. `creertables_RadovanovicMarko.sql`
2. `creerprocedures_RadovanovicMarko.sql`

Les tables suivent le modele du refuge : `ANIMAL`, `CONTACT`, `ROLE`, `PERSONNE_ROLE`,
`ANI_ENTREE`, `ANI_SORTIE`, `ADOPTION`, `COMPATIBILITE`, `ANI_COMPATIBILITE`,
`FAMILLE_ACCUEIL`, `VACCIN`, `VACCINATION`, etc.

## Connexion

Par defaut, l'application utilise :

```text
Host=localhost;Port=5432;Username=postgres;Password=MOT_DE_PASSE;Database=refuge_animaux
```

Pour utiliser une autre configuration sans modifier le code, definir la variable
d'environnement `REFUGE_ANIMAUX_CONNECTION`.

### Definir la variable sous Windows

Pour la definir uniquement dans la fenetre PowerShell actuelle :

```powershell
$env:REFUGE_ANIMAUX_CONNECTION="Host=localhost;Port=5432;Username=postgres;Password=MOT_DE_PASSE;Database=refuge_animaux"
dotnet run
```

Pour la definir durablement :

```powershell
[Environment]::SetEnvironmentVariable(
  "REFUGE_ANIMAUX_CONNECTION",
  "Host=localhost;Port=5432;Username=postgres;Password=MOT_DE_PASSE;Database=refuge_animaux",
  "User"
)
```

Apres la definition permanente, fermer puis rouvrir PowerShell, Rider ou VS Code
pour que la nouvelle variable soit prise en compte.

## Lancer l'application

```bash
dotnet restore
dotnet run
```

## Fonctionnalites

- Animaux : ajout avec entree, consultation, listes, description, particularites, couleurs, compatibilites, sortie, suppression
- Contacts : ajout, consultation, liste, modification, suppression, gestion de plusieurs roles
- Familles d'accueil : ajout et listes par animal ou par famille
- Adoptions : demandes, liste, modification de statut
- Vaccins / vaccinations : catalogue et vaccinations par animal
