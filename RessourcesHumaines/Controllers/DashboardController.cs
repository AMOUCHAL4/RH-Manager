using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RessourcesHumaines.Data;
using RessourcesHumaines.Helpers;
using RessourcesHumaines.Models.Enums;
using RessourcesHumaines.ViewModels;

namespace RessourcesHumaines.Controllers
{
    [Authorize(Roles = Roles.AdminRH)]
    public class DashboardController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var aujourdHui = DateTime.Today;

            var model = new DashboardViewModel
            {
                TotalEmployes = await _context.Employes.CountAsync(),
                TotalDepartements = await _context.Departements.CountAsync(),
                CongesEnAttente = await _context.Conges.CountAsync(c => c.Statut == StatutDemande.EnAttente),
                AttestationsEnAttente = await _context.DemandesAttestation.CountAsync(d => d.Statut == StatutDemande.EnAttente),
                MasseSalariale = await _context.Employes.SumAsync(e => (decimal?)e.Salaire) ?? 0,

                // Nombre d'employés par département (LINQ → GROUP BY côté SQL)
                EmployesParDepartement = await _context.Departements
                    .Select(d => new StatDepartement { Id = d.Id, Nom = d.Nom, NombreEmployes = d.Employes.Count() })
                    .OrderByDescending(s => s.NombreEmployes)
                    .ToListAsync(),

                // Employés actuellement en congé : congé validé couvrant la date du jour
                EmployesEnConge = await _context.Conges
                    .Include(c => c.Employe).ThenInclude(e => e!.Departement)
                    .Where(c => c.Statut == StatutDemande.Validee && c.DateDebut <= aujourdHui && c.DateFin >= aujourdHui)
                    .OrderBy(c => c.DateFin)
                    .ToListAsync(),

                DernieresDemandesConge = await _context.Conges
                    .Include(c => c.Employe)
                    .Where(c => c.Statut == StatutDemande.EnAttente)
                    .OrderBy(c => c.DateDemande)
                    .Take(5)
                    .ToListAsync(),

                DernieresDemandesAttestation = await _context.DemandesAttestation
                    .Include(d => d.Employe)
                    .Where(d => d.Statut == StatutDemande.EnAttente)
                    .OrderBy(d => d.DateDemande)
                    .Take(5)
                    .ToListAsync()
            };

            return View(model);
        }
    }
}
