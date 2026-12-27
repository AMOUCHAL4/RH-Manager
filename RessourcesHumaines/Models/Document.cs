using System.ComponentModel.DataAnnotations;
using RessourcesHumaines.Models.Enums;

namespace RessourcesHumaines.Models
{
    public class Document
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Type")]
        public TypeDocument Type { get; set; }

        [Required]
        [StringLength(255)]
        [Display(Name = "Nom du fichier")]
        public string NomFichier { get; set; } = string.Empty;

        // Chemin relatif au dossier de stockage (App_Data), jamais exposé publiquement
        [Required]
        [StringLength(500)]
        public string Chemin { get; set; } = string.Empty;

        [Display(Name = "Taille")]
        public long Taille { get; set; }

        [Display(Name = "Date d'ajout")]
        public DateTime DateAjout { get; set; } = DateTime.Now;

        public int EmployeId { get; set; }
        public Employe? Employe { get; set; }
    }
}
