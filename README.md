# GSB Ordonnances

Application de bureau (C# .NET 8, Windows Forms) qui permet aux médecins partenaires du laboratoire GSB de gérer leurs patients et de rédiger des ordonnances, enregistrées dans une base MySQL.

Projet fil rouge de 1re année BTS SIO SLAM (Nexa Digital School), réalisé seul en juin 2026.

## Prérequis

- Windows avec Visual Studio 2022 (charge de travail « Développement .NET Desktop ») et le SDK .NET 8
- Docker Desktop

## Lancer la base de données

```bash
cd gsb-bdd
docker compose up -d
```

- MySQL 8 : `localhost:3306`, base `gsb_ordonnances`, utilisateur `gsb` / `gsbpass`
- phpMyAdmin : http://localhost:8080 (même identifiant)

Le script `gsb-bdd/gsb_ordonnances.sql` crée les 7 tables et un jeu de test. Il n'est exécuté qu'à la première création du volume : après une modification du script, recréer la base avec :

```bash
docker compose down -v
docker compose up -d
```

## Lancer l'application

Ouvrir `GSB.slnx` dans Visual Studio, restaurer les paquets NuGet (MySql.Data, BCrypt.Net-Next, QuestPDF) puis lancer avec F5.

## Comptes de test

| Médecin | RPPS | Mot de passe |
|---|---|---|
| Dr Paul DURAND (généraliste) | 10101010101 | 1234 |
| Dr Claire MARTIN (cardiologue) | 20202020202 | 1234 |

Les mots de passe sont stockés hachés avec BCrypt, jamais en clair.

Données de test : 2 patients (Marie DUPONT, Jean LEROY), 3 médicaments, 3 allergies et une ordonnance de deux lignes pour Marie DUPONT.

## Base de données (7 tables)

```
PATIENT (numPatient, nom, prenom, dateNaissance, numeroSecu, Sex, poids, taille, patho)
MEDECIN (numMedecin, nom, prenom, dateNaissance, numeroRPPS, specialite, motDePasse)
ORDONNANCE (numOrdonnance, dateEmission, #numMedecin, #numPatient)
MEDICAMENT (codeMedicament, nom, dosage)
ALLERGIE (codeAllergie, libelle)
CONTENIR (#numOrdonnance, #codeMedicament, posologie, dureeJours)
ETRE_ALLERGIQUE (#numPatient, #codeAllergie)
```

- `ON DELETE RESTRICT` : on ne peut pas supprimer un médecin, un patient ou un médicament encore présent sur une ordonnance (l'application affiche alors un message clair, erreur MySQL 1451).
- `ON DELETE CASCADE` : supprimer une ordonnance supprime ses lignes ; supprimer un patient supprime ses allergies enregistrées.

## Architecture

```
ordonance/
├── Controllers/   logique métier et requêtes SQL paramétrées
├── DataAccess/    DbConnexion : ouverture de la connexion MySQL
├── Models/        classes métier (Patient, Doctor, Ordonnance, Medicament, OrdonnancePdf…)
└── *.cs           formulaires Windows Forms (aucune requête SQL dans les formulaires)
```
