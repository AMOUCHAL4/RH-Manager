<div align="center">

<img src="https://capsule-render.vercel.app/api?type=waving&color=0:512BD4,100:0EA5E9&height=200&section=header&text=RH%20Manager&fontSize=56&fontColor=ffffff&animation=fadeIn&desc=Gestion%20des%20ressources%20humaines%20-%20ASP.NET%20Core%20MVC&descSize=18&descAlignY=68" alt="RH Manager" width="100%"/>

![.NET](https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap_5-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)
![Chart.js](https://img.shields.io/badge/Chart.js-FF6384?style=for-the-badge&logo=chartdotjs&logoColor=white)

**Application web qui remplace le suivi des employés et des congés sur Excel.**
Projet .NET 4IIR — EMSI

</div>

---

## ✨ Modules

| Module | Fonctionnalités |
|---|---|
| 🔐 **Authentification** | Connexion, déconnexion, accès par rôle |
| 👥 **Employés** | CRUD, recherche par nom, filtre par département, pagination |
| 🏢 **Départements** | CRUD, employés d'un département |
| 🌴 **Congés** | Demande, calcul des jours ouvrés, validation / refus, historique |
| 📁 **Documents** | CIN, diplômes, contrat, CV (PDF/JPG/PNG, 5 Mo max) et attestations PDF |
| 📊 **Tableau de bord** | Chiffres clés, employés par département, employés en congé |

## 👥 Équipe et répartition des tâches

| Membre | Tâches |
|---|---|
| **Houssam Amouchal** | Authentification et rôles (ASP.NET Core Identity), module Employés (CRUD, recherche, pagination) |
| **Mohamed Amine Mouh** | Module Départements, module Congés (demande, jours ouvrés, validation / refus, historique) |
| **Souhail Kinana** | Documents et attestations PDF, tableau de bord et graphiques Chart.js |

---

## 🧱 Architecture

```mermaid
flowchart LR
    U([Utilisateur]) --> V[Vues Razor]
    V <--> C[Controllers]
    C --> S[Services<br/>Fichiers - PDF]
    C --> E[Entity Framework Core 8]
    E --> D[(SQL Server)]
    C --> I[ASP.NET Core Identity<br/>AdminRH - Employe]
    I --> E
```

## 🛠️ Technologies

- C# / ASP.NET Core MVC (.NET 8), Visual Studio 2022
- Entity Framework Core 8 (Code First, migrations) et LINQ
- SQL Server
- ASP.NET Core Identity (mots de passe hachés, rôles, `[Authorize]`)
- Razor, Bootstrap 5, Bootstrap Icons, Chart.js
- `IFormFile` pour l'upload, QuestPDF pour les attestations

## 🚀 Lancer le projet

1. Ouvrir `RessourcesHumaines.sln` dans Visual Studio 2022.
2. Vérifier la chaîne de connexion `DefaultConnection` dans `appsettings.json`.
3. Dans la console du Gestionnaire de package :
   ```
   Update-Database
   ```
4. Lancer avec `F5`. Les données de test sont créées au premier démarrage.

## 🔑 Comptes de démonstration (données de test)

| Rôle | E-mail | Mot de passe |
|---|---|---|
| Administrateur RH | `admin@rh.ma` | `Admin@123` |
| Employé | `youssef.elamrani@rh.ma` (et les autres employés) | `Employe@123` |

## 📂 Structure

```
RessourcesHumaines/
├── Controllers/   Compte, Dashboard, Employes, Departements, Conges, Documents, Attestations, MonEspace
├── Models/        Departement, Employe, Conge, Document, DemandeAttestation, ApplicationUser, Enums
├── ViewModels/    Connexion, Dashboard, EmployeIndex, Dossier, MonEspace
├── Data/          ApplicationDbContext, DbSeeder
├── Services/      FichierService, AttestationPdfService
├── Helpers/       ListePaginee, CalculJours, EnumExtensions, Roles
├── Views/         une vue Razor par action
└── App_Data/      fichiers uploadés et PDF générés (hors Git)
```
