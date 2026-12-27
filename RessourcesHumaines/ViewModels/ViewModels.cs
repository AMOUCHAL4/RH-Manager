using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using RessourcesHumaines.Helpers;
using RessourcesHumaines.Models;
using RessourcesHumaines.Models.Enums;

namespace RessourcesHumaines.ViewModels
{
    public class ConnexionViewModel
    {
        [Required(ErrorMessage = "L'e-mail est obligatoire.")]
        [EmailAddress(ErrorMessage = "Adresse e-mail invalide.")]
        [Display(Name = "Adresse e-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string MotDePasse { get; set; } = string.Empty;

        [Display(Name = "Se souvenir de moi")]
        public bool SeSouvenir { get; set; }

        public string? ReturnUrl { get; set; }
    }

    public class StatDepartement
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public int NombreEmployes { get; set; }
    }

    public class DashboardViewModel
    {
        public int TotalEmployes { get; set; }
        public int TotalDepartements { get; set; }
        public int CongesEnAttente { get; set; }
        public int AttestationsEnAttente { get; set; }
        public decimal MasseSalariale { get; set; }
        public List<StatDepartement> EmployesParDepartement { get; set; } = new();
        public List<Conge> EmployesEnConge { get; set; } = new();
        public List<Conge> DernieresDemandesConge { get; set; } = new();
        public List<DemandeAttestation> DernieresDemandesAttestation { get; set; } = new();
    }

    public class EmployeIndexViewModel
    {
        public ListePaginee<Employe> Employes { get; set; } = null!;
        public string? Recherche { get; set; }
        public int? DepartementId { get; set; }
        public SelectList? Departements { get; set; }
    }

    public class DossierViewModel
    {
        public Employe Employe { get; set; } = null!;
        public List<Document> Documents { get; set; } = new();

        [Display(Name = "Type de document")]
        public TypeDocument TypeDocument { get; set; }

        [Display(Name = "Fichier (PDF, JPG ou PNG — 5 Mo max.)")]
        public IFormFile? Fichier { get; set; }
    }

    public class MonEspaceViewModel
    {
        public Employe Employe { get; set; } = null!;
        public int JoursPrisCetteAnnee { get; set; }
        public int CongesEnAttente { get; set; }
        public int AttestationsDisponibles { get; set; }
        public Conge? CongeEnCours { get; set; }
        public List<Conge> DerniersConges { get; set; } = new();
        public List<DemandeAttestation> DernieresAttestations { get; set; } = new();
    }
}
