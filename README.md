# MediLabo Solutions

Application web d'aide à la détection du risque de diabète de type 2, développée en microservices ASP.NET Core (.NET 10).

## Rôles

| Rôle | Accès |
|---|---|
| **Organisateur** | Voir, ajouter et modifier les informations personnelles des patients |
| **Praticien** | Les mêmes droits, plus l'historique des notes (ajout et modification) et l'évaluation du risque de diabète |

## Architecture

| Service | Rôle | Base de données |
|---|---|---|
| **Front** | Interface web (ASP.NET Core MVC). Seul point d'entrée, en HTTPS | — |
| **Gateway** | Passerelle Ocelot : redirige les requêtes vers Users ou Factory | — |
| **Users** | Authentification (ASP.NET Identity) et création du token JWT | SQL Server |
| **Factory** | Orchestrateur : appelle les microservices, assemble les données et uniformise les erreurs | — |
| **Patients** | Informations personnelles des patients | SQL Server |
| **Historic** | Notes des praticiens | MongoDB |
| **DiabetesAlgorithm** | Calcul du risque de diabète (sans base de données) | — |

Trajet d'une requête :

```text
Navigateur → Front (HTTPS) → Gateway → Users     (connexion)
                                     → Factory  → Patients
                                                → Historic
                                                → DiabetesAlgorithm
```

- Le Front garde le token JWT dans un cookie d'authentification et l'envoie à la Gateway à chaque requête.
- Chaque microservice vérifie lui-même le token et le rôle de l'utilisateur.
- Les microservices sont indépendants : seul Factory les connaît et les appelle.
- Les échanges internes se font en HTTP sur le réseau Docker. Seul le Front est exposé, en HTTPS.

## Prérequis

- **Windows** avec **Visual Studio 2022** (version compatible .NET 10) et la charge de travail « Développement ASP.NET et web », qui inclut les outils conteneurs
- **Docker Desktop**, démarré avant le lancement
- Au moins **8 Go de RAM** : l'application lance 10 conteneurs, dont deux SQL Server qui demandent chacun 2 Go

> Mac et Linux ne sont pas pris en charge : le certificat HTTPS du Front est celui que Visual Studio génère sous Windows.

## Lancement

### Premier lancement (obligatoire, depuis Visual Studio)

1. Cloner le dépôt et ouvrir `MediLaboSolutions.slnx` dans Visual Studio.
2. Vérifier que Docker Desktop est démarré.
3. Choisir **docker-compose** comme projet de démarrage, puis lancer avec **F5**.
4. Accepter le certificat de développement HTTPS si Visual Studio le propose.

Au premier lancement, Docker télécharge les images de SQL Server et de MongoDB, puis construit les 7 services : cela peut prendre plusieurs minutes.

Les bases de données sont créées automatiquement au démarrage :
- **Users** et **Patients** appliquent leurs migrations Entity Framework ;
- les comptes de démonstration, les 20 patients et leurs notes sont ajoutés.

L'application est ensuite disponible à l'adresse : **https://localhost:7147**

### Lancements suivants

Une fois le premier lancement fait depuis Visual Studio (qui crée le certificat HTTPS), l'application peut aussi être lancée en ligne de commande, depuis la racine du dépôt :

```bash
docker compose up --build
```

Pour l'arrêter :

```bash
docker compose down
```

Les données sont conservées dans des volumes Docker entre deux lancements.

## Comptes de démonstration

| Rôle | Nom d'utilisateur | Mot de passe |
|---|---|---|
| Organisateur | `Claire.Morel1984` | `MOT_DE_PASSE_ORGANISATEUR` |
| Praticien | `Julien.Garnier1979` | `MOT_DE_PASSE_PRATICIEN` |

La page de connexion propose aussi deux boutons qui remplissent automatiquement ces comptes.

## Configuration et secrets

Les valeurs sensibles sont regroupées dans le fichier **`.env`**, à la racine du dépôt. Docker Compose le lit automatiquement et transmet ses valeurs aux conteneurs sous forme de variables d'environnement :

| Variable | Utilisation |
|---|---|
| `JWT_KEY` | Clé de signature des tokens JWT (Users, Patients, Historic, DiabetesAlgorithm, Factory) |
| `USERS_DB_PASSWORD` | Mot de passe du SQL Server de Users |
| `PATIENTS_DB_PASSWORD` | Mot de passe du SQL Server de Patients |
| `HISTORIC_DB_USER`, `HISTORIC_DB_PASSWORD` | Identifiants du MongoDB de Historic |

> **Valeurs de démonstration uniquement.** Ce fichier est volontairement versionné pour que l'application se lance sans configuration. En production, ces valeurs seraient fournies par de vraies variables d'environnement ou un coffre à secrets, et le fichier `.env` ne serait pas versionné.

Les conteneurs tournent en environnement `Development`, pour disposer des données et des comptes de démonstration.

## Tests

Un projet de tests xUnit par service, dans le dossier `xUnitTest` :

| Projet | Contenu |
|---|---|
| `UsersTest` | Modèles, services et controller de connexion (base SQLite en mémoire) |
| `PatientsTest` | Modèles, service avec vrai repository, controller (base SQLite en mémoire) |
| `HistoricTest` | Service et controller, avec un vrai MongoDB temporaire (EphemeralMongo) |
| `DiabetesAlgorithmTest` | Calcul du risque selon l'âge, le genre et les déclencheurs |
| `FactoryTest` | Services et controllers, avec de faux microservices qui renvoient leurs vraies réponses JSON |
| `FrontTest` | Services et controllers, avec un faux Factory |

Les tests se lancent depuis l'Explorateur de tests de Visual Studio, ou en ligne de commande :

```bash
dotnet test
```

Ils n'ont besoin ni de Docker ni d'une base de données installée.

## Base de données : normalisation (3NF)

La table `Patients` (SQL Server) respecte la troisième forme normale :

- **une seule valeur par colonne** : l'adresse postale est découpée en `Street`, `PostalCode` et `City` ;
- **une clé simple** (`Id`) : chaque colonne dépend de toute la clé ;
- **aucune colonne ne dépend d'une autre colonne** : chaque information décrit le patient lui-même. Un code postal pouvant correspondre à plusieurs communes, `City` ne dépend pas de `PostalCode` ;
- **aucune donnée calculable n'est stockée** : l'âge est calculé à partir de la date de naissance ;
- **les autres données référencent le patient par sa clé** : une note ne contient que le `PatientId`, jamais le nom du patient.

Conformément aux besoins, l'adresse postale et le numéro de téléphone sont optionnels.

## Green Code

Pratiques déjà en place :

- **Pagination côté serveur** : seuls les patients de la page affichée sont lus en base et transmis (100 au maximum par page).
- **Lecture sans suivi** (`AsNoTracking`) pour la liste des patients : Entity Framework ne garde pas en mémoire des objets qui ne seront pas modifiés.
- **Appels limités au besoin du rôle** : pour l'Organisateur, Factory n'appelle ni Historic ni DiabetesAlgorithm.
- **Aucune donnée calculable stockée** : l'âge et le risque de diabète sont calculés à la demande.

Pistes d'amélioration :

- **Compresser les réponses HTTP** (Response Compression d'ASP.NET Core) pour réduire le volume échangé.
- **Utiliser des images Docker plus légères** pour réduire la taille des téléchargements et le stockage.
- **Réduire le niveau des logs en production** pour limiter les écritures.

## Limites connues

- L'application est **déployable** (conteneurs Docker), mais **pas prête pour une mise en production** : les secrets sont des valeurs de démonstration, les comptes et les patients de démonstration doivent être retirés, et le certificat HTTPS est celui de développement de Visual Studio.
- Les SQL Server utilisent le compte administrateur `sa` : en production, chaque service aurait un compte limité à sa propre base.
- Lancement pris en charge uniquement sous Windows avec Visual Studio (voir Prérequis).