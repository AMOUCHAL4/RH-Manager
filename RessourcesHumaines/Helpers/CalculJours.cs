namespace RessourcesHumaines.Helpers
{
    public static class CalculJours
    {
        // Nombre de jours ouvrés (lundi → vendredi) entre deux dates incluses
        public static int JoursOuvres(DateTime debut, DateTime fin)
        {
            if (fin.Date < debut.Date) return 0;
            int jours = 0;
            for (var d = debut.Date; d <= fin.Date; d = d.AddDays(1))
            {
                if (d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday)
                    jours++;
            }
            return jours;
        }
    }
}
