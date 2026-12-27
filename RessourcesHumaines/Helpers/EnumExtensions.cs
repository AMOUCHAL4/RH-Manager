using System.ComponentModel.DataAnnotations;
using System.Reflection;
using RessourcesHumaines.Models.Enums;

namespace RessourcesHumaines.Helpers
{
    public static class EnumExtensions
    {
        public static string Libelle(this Enum valeur)
        {
            var membre = valeur.GetType().GetMember(valeur.ToString()).FirstOrDefault();
            var display = membre?.GetCustomAttribute<DisplayAttribute>();
            return display?.GetName() ?? valeur.ToString();
        }

        public static string CouleurBadge(this StatutDemande statut) => statut switch
        {
            StatutDemande.Validee => "success",
            StatutDemande.Refusee => "danger",
            _ => "warning"
        };

        public static string Icone(this StatutDemande statut) => statut switch
        {
            StatutDemande.Validee => "bi-check-circle-fill",
            StatutDemande.Refusee => "bi-x-circle-fill",
            _ => "bi-hourglass-split"
        };
    }
}
