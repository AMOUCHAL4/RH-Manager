using System.ComponentModel.DataAnnotations;
using RessourcesHumaines.Helpers;
using RessourcesHumaines.Models.Enums;

namespace RessourcesHumaines.Models
{
    public class Conge : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le type de congé est obligatoire.")]
        [Display(Name = "Type de congé")]
        public TypeConge Type { get; set; }

        [Required(ErrorMessage = "La date de début est obligatoire.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date de début")]
        public DateTime DateDebut { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "La date de fin est obligatoire.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date de fin")]
        public DateTime DateFin { get; set; } = DateTime.Today.AddDays(1);

        [Display(Name = "Nombre de jours")]
        public int NombreJours { get; set; }

        [Required(ErrorMessage = "Le motif est obligatoire.")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Le motif doit contenir entre 5 et 500 caractères.")]
        [Display(Name = "Motif")]
        public string Motif { get; set; } = string.Empty;

        [Display(Name = "Statut")]
        public StatutDemande Statut { get; set; } = StatutDemande.EnAttente;

        [Display(Name = "Date de la demande")]
        public DateTime DateDemande { get; set; } = DateTime.Now;

        [Display(Name = "Date de traitement")]
        public DateTime? DateTraitement { get; set; }

        [StringLength(300)]
        [Display(Name = "Commentaire RH")]
        public string? CommentaireRH { get; set; }

        public int EmployeId { get; set; }
        public Employe? Employe { get; set; }

        // Règle métier : la date de fin doit être après (ou égale à) la date de début
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DateFin.Date < DateDebut.Date)
            {
                yield return new ValidationResult(
                    "La date de fin doit être postérieure à la date de début.",
                    new[] { nameof(DateFin) });
            }
            else if (CalculJours.JoursOuvres(DateDebut, DateFin) == 0)
            {
                yield return new ValidationResult(
                    "La période choisie ne contient aucun jour ouvré (lundi au vendredi).",
                    new[] { nameof(DateFin) });
            }
        }
    }
}
