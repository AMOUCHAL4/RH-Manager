using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RessourcesHumaines.Data;
using RessourcesHumaines.Helpers;
using RessourcesHumaines.Models;
using RessourcesHumaines.Models.Enums;
using RessourcesHumaines.ViewModels;

namespace RessourcesHumaines.Controllers
{
    // Espace personnel de l'employé : profil et suivi de ses demandes
    [Authorize(Roles = Roles.Employe)]
    public class MonEspaceController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public MonEspaceController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var employeId = await EmployeConnecteIdAsync(_userManager, User);
            if (employeId == null) return Forbid();

            var employe = await _context.Employes
                .Include(e => e.Departement)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == employeId);
            if (employe == null) return NotFound();

            var aujourdHui = DateTime.Today;
            var conges = _context.Conges.Where(c => c.EmployeId == employeId);

            var model = new MonEspaceViewModel
            {
                Employe = employe,
                JoursPrisCetteAnnee = await conges
                    .Where(c => c.Statut == StatutDemande.Validee && c.DateDebut.Year == aujourdHui.Year)
                    .SumAsync(c => c.NombreJours),
                CongesEnAttente = await conges.CountAsync(c => c.Statut == StatutDemande.EnAttente),
                CongeEnCours = await conges.FirstOrDefaultAsync(c =>
                    c.Statut == StatutDemande.Validee && c.DateDebut <= aujourdHui && c.DateFin >= aujourdHui),
                DerniersConges = await conges.OrderByDescending(c => c.DateDemande).Take(4).ToListAsync(),
                AttestationsDisponibles = await _context.DemandesAttestation
                    .CountAsync(d => d.EmployeId == employeId && d.Statut == StatutDemande.Validee),
                DernieresAttestations = await _context.DemandesAttestation
                    .Where(d => d.EmployeId == employeId)
                    .OrderByDescending(d => d.DateDemande).Take(4).ToListAsync()
            };

            return View(model);
        }
    }
}
