using System.ComponentModel.DataAnnotations;

namespace RessourcesHumaines.Models
{
    public class Departement
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du département est obligatoire.")]
        [StringLength(100, ErrorMessage = "Le nom ne doit pas dépasser 100 caractères.")]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La description ne doit pas dépasser 500 caractères.")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        // Un département contient plusieurs employés (1 → N)
        public ICollection<Employe> Employes { get; set; } = new List<Employe>();
    }
}
