using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RessourcesHumaines.Models
{
    public class Employe
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(60)]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(60)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'e-mail est obligatoire.")]
        [EmailAddress(ErrorMessage = "Adresse e-mail invalide.")]
        [StringLength(150)]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le téléphone est obligatoire.")]
        [RegularExpression(@"^(\+212|0)[5-7][0-9]{8}$", ErrorMessage = "Format attendu : 06XXXXXXXX ou +2126XXXXXXXX.")]
        [StringLength(20)]
        [Display(Name = "Téléphone")]
        public string Telephone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le poste est obligatoire.")]
        [StringLength(100)]
        [Display(Name = "Poste")]
        public string Poste { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le salaire est obligatoire.")]
        [Range(3000, 200000, ErrorMessage = "Le salaire doit être compris entre 3 000 et 200 000 MAD.")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Salaire (MAD)")]
        public decimal Salaire { get; set; }

        [Required(ErrorMessage = "La date d'embauche est obligatoire.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date d'embauche")]
        public DateTime DateEmbauche { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Veuillez choisir un département.")]
        [Display(Name = "Département")]
        public int DepartementId { get; set; }

        public Departement? Departement { get; set; }

        public ICollection<Conge> Conges { get; set; } = new List<Conge>();
        public ICollection<Document> Documents { get; set; } = new List<Document>();
        public ICollection<DemandeAttestation> DemandesAttestation { get; set; } = new List<DemandeAttestation>();

        [NotMapped]
        [Display(Name = "Nom complet")]
        public string NomComplet => $"{Prenom} {Nom}";

        [NotMapped]
        public string Initiales =>
            $"{(Prenom.Length > 0 ? Prenom[0] : ' ')}{(Nom.Length > 0 ? Nom[0] : ' ')}".ToUpper();
    }
}
