using System.ComponentModel.DataAnnotations;
using RessourcesHumaines.Models.Enums;

namespace RessourcesHumaines.Models
{
    public class DemandeAttestation
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le type d'attestation est obligatoire.")]
        [Display(Name = "Type d'attestation")]
        public TypeAttestation Type { get; set; }

        [Display(Name = "Date de la demande")]
        public DateTime DateDemande { get; set; } = DateTime.Now;

        [Display(Name = "Statut")]
        public StatutDemande Statut { get; set; } = StatutDemande.EnAttente;

        [Display(Name = "Date de traitement")]
        public DateTime? DateTraitement { get; set; }

        [StringLength(500)]
        public string? CheminPdf { get; set; }

        public int EmployeId { get; set; }
        public Employe? Employe { get; set; }
    }
}
