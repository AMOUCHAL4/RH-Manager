using System.ComponentModel.DataAnnotations;

namespace RessourcesHumaines.Models.Enums
{
    public enum StatutDemande
    {
        [Display(Name = "En attente")] EnAttente = 0,
        [Display(Name = "Validée")] Validee = 1,
        [Display(Name = "Refusée")] Refusee = 2
    }

    public enum TypeConge
    {
        [Display(Name = "Congé annuel")] Annuel = 0,
        [Display(Name = "Congé maladie")] Maladie = 1,
        [Display(Name = "Congé maternité / paternité")] Maternite = 2,
        [Display(Name = "Congé exceptionnel")] Exceptionnel = 3,
        [Display(Name = "Congé sans solde")] SansSolde = 4
    }

    public enum TypeDocument
    {
        [Display(Name = "CIN")] CIN = 0,
        [Display(Name = "Diplôme")] Diplome = 1,
        [Display(Name = "Contrat de travail")] Contrat = 2,
        [Display(Name = "CV")] CV = 3
    }

    public enum TypeAttestation
    {
        [Display(Name = "Attestation de travail")] Travail = 0,
        [Display(Name = "Attestation de salaire")] Salaire = 1
    }
}
