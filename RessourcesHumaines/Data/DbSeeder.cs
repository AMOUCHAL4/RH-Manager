using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RessourcesHumaines.Helpers;
using RessourcesHumaines.Models;
using RessourcesHumaines.Models.Enums;

namespace RessourcesHumaines.Data
{
    // Données de test : rôles, compte administrateur RH, départements, employés, congés et demandes
    public static class DbSeeder
    {
        public const string EmailAdmin = "admin@rh.ma";
        public const string MotDePasseAdmin = "Admin@123";
        public const string MotDePasseEmploye = "Employe@123";

        public static async Task InitialiserAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            // 1. Rôles
            foreach (var role in new[] { Roles.AdminRH, Roles.Employe })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // 2. Compte administrateur RH
            if (await userManager.FindByEmailAsync(EmailAdmin) == null)
            {
                var admin = new ApplicationUser { UserName = EmailAdmin, Email = EmailAdmin, EmailConfirmed = true };
                var res = await userManager.CreateAsync(admin, MotDePasseAdmin);
                if (res.Succeeded) await userManager.AddToRoleAsync(admin, Roles.AdminRH);
            }

            if (await context.Departements.AnyAsync()) return;

            // 3. Départements
            var departements = new List<Departement>
            {
                new() { Nom = "Informatique", Description = "Développement, infrastructure et support technique." },
                new() { Nom = "Ressources Humaines", Description = "Recrutement, paie, formation et administration du personnel." },
                new() { Nom = "Finance", Description = "Comptabilité, contrôle de gestion et trésorerie." },
                new() { Nom = "Commercial", Description = "Ventes, relation client et marketing." },
                new() { Nom = "Logistique", Description = "Achats, stocks et transport." }
            };
            context.Departements.AddRange(departements);
            await context.SaveChangesAsync();

            int D(string nom) => departements.First(d => d.Nom == nom).Id;

            // 4. Employés
            var employes = new List<Employe>
            {
                new() { Nom = "El Amrani", Prenom = "Youssef", Email = "youssef.elamrani@rh.ma", Telephone = "0612345678", Poste = "Développeur .NET", Salaire = 14500, DateEmbauche = new DateTime(2021, 3, 1), DepartementId = D("Informatique") },
                new() { Nom = "Benali", Prenom = "Salma", Email = "salma.benali@rh.ma", Telephone = "0623456789", Poste = "Cheffe de projet IT", Salaire = 21000, DateEmbauche = new DateTime(2019, 9, 15), DepartementId = D("Informatique") },
                new() { Nom = "Tazi", Prenom = "Omar", Email = "omar.tazi@rh.ma", Telephone = "0634567890", Poste = "Administrateur systèmes", Salaire = 12800, DateEmbauche = new DateTime(2022, 1, 10), DepartementId = D("Informatique") },
                new() { Nom = "Idrissi", Prenom = "Nadia", Email = "nadia.idrissi@rh.ma", Telephone = "0645678901", Poste = "Chargée de recrutement", Salaire = 11000, DateEmbauche = new DateTime(2020, 6, 1), DepartementId = D("Ressources Humaines") },
                new() { Nom = "Alaoui", Prenom = "Karim", Email = "karim.alaoui@rh.ma", Telephone = "0656789012", Poste = "Gestionnaire de paie", Salaire = 10500, DateEmbauche = new DateTime(2023, 2, 20), DepartementId = D("Ressources Humaines") },
                new() { Nom = "Berrada", Prenom = "Imane", Email = "imane.berrada@rh.ma", Telephone = "0667890123", Poste = "Comptable", Salaire = 9800, DateEmbauche = new DateTime(2021, 11, 5), DepartementId = D("Finance") },
                new() { Nom = "Chraibi", Prenom = "Mehdi", Email = "mehdi.chraibi@rh.ma", Telephone = "0678901234", Poste = "Contrôleur de gestion", Salaire = 16000, DateEmbauche = new DateTime(2018, 4, 2), DepartementId = D("Finance") },
                new() { Nom = "Fassi", Prenom = "Hajar", Email = "hajar.fassi@rh.ma", Telephone = "0689012345", Poste = "Responsable commerciale", Salaire = 18500, DateEmbauche = new DateTime(2017, 7, 17), DepartementId = D("Commercial") },
                new() { Nom = "Ouazzani", Prenom = "Anas", Email = "anas.ouazzani@rh.ma", Telephone = "0690123456", Poste = "Commercial terrain", Salaire = 8500, DateEmbauche = new DateTime(2024, 3, 4), DepartementId = D("Commercial") },
                new() { Nom = "Lahlou", Prenom = "Sara", Email = "sara.lahlou@rh.ma", Telephone = "0701234567", Poste = "Chargée marketing digital", Salaire = 9900, DateEmbauche = new DateTime(2023, 9, 11), DepartementId = D("Commercial") },
                new() { Nom = "Kettani", Prenom = "Hamza", Email = "hamza.kettani@rh.ma", Telephone = "0712345678", Poste = "Responsable logistique", Salaire = 15500, DateEmbauche = new DateTime(2020, 1, 6), DepartementId = D("Logistique") },
                new() { Nom = "Bennani", Prenom = "Fatima Zahra", Email = "fz.bennani@rh.ma", Telephone = "0723456789", Poste = "Acheteuse", Salaire = 10200, DateEmbauche = new DateTime(2022, 10, 3), DepartementId = D("Logistique") },
            };
            context.Employes.AddRange(employes);
            await context.SaveChangesAsync();

            // 5. Un compte de connexion par employé
            foreach (var emp in employes)
            {
                var user = new ApplicationUser { UserName = emp.Email, Email = emp.Email, EmailConfirmed = true, EmployeId = emp.Id };
                var res = await userManager.CreateAsync(user, MotDePasseEmploye);
                if (res.Succeeded) await userManager.AddToRoleAsync(user, Roles.Employe);
            }

            // 6. Congés (certains en cours aujourd'hui pour alimenter le tableau de bord)
            var aujourdHui = DateTime.Today;
            Conge NouveauConge(Employe e, TypeConge type, DateTime debut, DateTime fin, string motif, StatutDemande statut) => new()
            {
                EmployeId = e.Id, Type = type, DateDebut = debut, DateFin = fin,
                NombreJours = CalculJours.JoursOuvres(debut, fin), Motif = motif, Statut = statut,
                DateDemande = debut.AddDays(-10),
                DateTraitement = statut == StatutDemande.EnAttente ? null : debut.AddDays(-8)
            };

            context.Conges.AddRange(
                NouveauConge(employes[0], TypeConge.Annuel, aujourdHui.AddDays(-2), aujourdHui.AddDays(5), "Vacances en famille à Marrakech.", StatutDemande.Validee),
                NouveauConge(employes[7], TypeConge.Maladie, aujourdHui.AddDays(-1), aujourdHui.AddDays(2), "Arrêt maladie avec certificat médical.", StatutDemande.Validee),
                NouveauConge(employes[10], TypeConge.Exceptionnel, aujourdHui, aujourdHui.AddDays(1), "Mariage d'un proche.", StatutDemande.Validee),
                NouveauConge(employes[1], TypeConge.Annuel, aujourdHui.AddDays(14), aujourdHui.AddDays(25), "Congé annuel de fin d'année.", StatutDemande.EnAttente),
                NouveauConge(employes[3], TypeConge.Annuel, aujourdHui.AddDays(7), aujourdHui.AddDays(11), "Voyage personnel.", StatutDemande.EnAttente),
                NouveauConge(employes[5], TypeConge.SansSolde, aujourdHui.AddDays(20), aujourdHui.AddDays(30), "Projet personnel à l'étranger.", StatutDemande.EnAttente),
                NouveauConge(employes[2], TypeConge.Annuel, aujourdHui.AddDays(-60), aujourdHui.AddDays(-50), "Congé d'été.", StatutDemande.Validee),
                NouveauConge(employes[8], TypeConge.Annuel, aujourdHui.AddDays(-30), aujourdHui.AddDays(-27), "Déménagement.", StatutDemande.Refusee),
                NouveauConge(employes[0], TypeConge.Maladie, aujourdHui.AddDays(-90), aujourdHui.AddDays(-88), "Grippe.", StatutDemande.Validee)
            );

            // 7. Demandes d'attestation en attente
            context.DemandesAttestation.AddRange(
                new DemandeAttestation { EmployeId = employes[0].Id, Type = TypeAttestation.Travail, DateDemande = aujourdHui.AddDays(-1) },
                new DemandeAttestation { EmployeId = employes[4].Id, Type = TypeAttestation.Salaire, DateDemande = aujourdHui.AddDays(-3) },
                new DemandeAttestation { EmployeId = employes[9].Id, Type = TypeAttestation.Travail, DateDemande = aujourdHui }
            );

            await context.SaveChangesAsync();
        }
    }
}
