using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RessourcesHumaines.Data;
using RessourcesHumaines.Helpers;
using RessourcesHumaines.Models;
using RessourcesHumaines.Models.Enums;

namespace RessourcesHumaines.Controllers
{
    public class CongesController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CongesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ===================== Espace Administrateur RH =====================

        // GET: Conges?statut=EnAttente
        [Authorize(Roles = Roles.AdminRH)]
        public async Task<IActionResult> Index(StatutDemande? statut = StatutDemande.EnAttente, bool tous = false)
        {
            var requete = _context.Conges
                .Include(c => c.Employe).ThenInclude(e => e!.Departement)
                .AsNoTracking()
                .AsQueryable();

            if (!tous && statut.HasValue)
                requete = requete.Where(c => c.Statut == statut.Value);

            ViewBag.Statut = tous ? null : statut;
            ViewBag.Compteurs = await _context.Conges
                .GroupBy(c => c.Statut)
                .Select(g => new { Statut = g.Key, Nombre = g.Count() })
                .ToDictionaryAsync(x => x.Statut, x => x.Nombre);

            var conges = await requete
                .OrderBy(c => c.Statut)
                .ThenByDescending(c => c.DateDemande)
                .ToListAsync();

            return View(conges);
        }

        // POST: Conges/Valider/5
        [Authorize(Roles = Roles.AdminRH)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Valider(int id, string? commentaire) => Traiter(id, StatutDemande.Validee, commentaire);

        // POST: Conges/Refuser/5
        [Authorize(Roles = Roles.AdminRH)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Refuser(int id, string? commentaire) => Traiter(id, StatutDemande.Refusee, commentaire);

        private async Task<IActionResult> Traiter(int id, StatutDemande nouveauStatut, string? commentaire)
        {
            var conge = await _context.Conges.Include(c => c.Employe).FirstOrDefaultAsync(c => c.Id == id);
            if (conge == null) return NotFound();

            if (conge.Statut != StatutDemande.EnAttente)
            {
                Erreur("Cette demande a déjà été traitée.");
                return RedirectToAction(nameof(Index));
            }

            conge.Statut = nouveauStatut;
            conge.DateTraitement = DateTime.Now;
            conge.CommentaireRH = string.IsNullOrWhiteSpace(commentaire) ? null : commentaire.Trim();
            await _context.SaveChangesAsync();

            var verbe = nouveauStatut == StatutDemande.Validee ? "validée" : "refusée";
            Succes($"La demande de congé de {conge.Employe?.NomComplet} a été {verbe}.");
            return RedirectToAction(nameof(Index));
        }

        // ===================== Espace Employé =====================

        // GET: Conges/MesConges — historique des demandes de l'employé connecté
        [Authorize(Roles = Roles.Employe)]
        public async Task<IActionResult> MesConges()
        {
            var employeId = await EmployeConnecteIdAsync(_userManager, User);
            if (employeId == null) return Forbid();

            var conges = await _context.Conges
                .Where(c => c.EmployeId == employeId)
                .OrderByDescending(c => c.DateDemande)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.JoursPris = conges
                .Where(c => c.Statut == StatutDemande.Validee && c.DateDebut.Year == DateTime.Today.Year)
                .Sum(c => c.NombreJours);

            return View(conges);
        }

        // GET: Conges/Create
        [Authorize(Roles = Roles.Employe)]
        public IActionResult Create() => View(new Conge());

        // POST: Conges/Create
        [Authorize(Roles = Roles.Employe)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Type,DateDebut,DateFin,Motif")] Conge conge)
        {
            var employeId = await EmployeConnecteIdAsync(_userManager, User);
            if (employeId == null) return Forbid();

            if (conge.DateDebut.Date < DateTime.Today)
                ModelState.AddModelError(nameof(Conge.DateDebut), "La date de début ne peut pas être dans le passé.");

            // Pas de chevauchement avec une demande existante (en attente ou validée)
            var chevauchement = await _context.Conges.AnyAsync(c =>
                c.EmployeId == employeId &&
                c.Statut != StatutDemande.Refusee &&
                c.DateDebut <= conge.DateFin && c.DateFin >= conge.DateDebut);
            if (chevauchement)
                ModelState.AddModelError(string.Empty, "Vous avez déjà une demande de congé sur cette période.");

            if (!ModelState.IsValid) return View(conge);

            conge.EmployeId = employeId.Value;
            conge.NombreJours = CalculJours.JoursOuvres(conge.DateDebut, conge.DateFin); // calcul automatique
            conge.Statut = StatutDemande.EnAttente;
            conge.DateDemande = DateTime.Now;

            _context.Conges.Add(conge);
            await _context.SaveChangesAsync();

            Succes($"Votre demande de {conge.NombreJours} jour(s) ouvré(s) a été envoyée au service RH.");
            return RedirectToAction(nameof(MesConges));
        }

        // POST: Conges/Annuler/5 — l'employé peut annuler une demande encore en attente
        [Authorize(Roles = Roles.Employe)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuler(int id)
        {
            var employeId = await EmployeConnecteIdAsync(_userManager, User);
            var conge = await _context.Conges.FirstOrDefaultAsync(c => c.Id == id && c.EmployeId == employeId);
            if (conge == null) return NotFound();

            if (conge.Statut != StatutDemande.EnAttente)
            {
                Erreur("Seules les demandes en attente peuvent être annulées.");
                return RedirectToAction(nameof(MesConges));
            }

            _context.Conges.Remove(conge);
            await _context.SaveChangesAsync();
            Succes("Votre demande a été annulée.");
            return RedirectToAction(nameof(MesConges));
        }
    }
}
