using Microsoft.EntityFrameworkCore;

namespace RessourcesHumaines.Helpers
{
    // Pagination réalisée avec LINQ (Skip / Take) côté base de données
    public class ListePaginee<T> : List<T>
    {
        public int PageActuelle { get; }
        public int TotalPages { get; }
        public int TotalElements { get; }
        public int TaillePage { get; }

        public bool APagePrecedente => PageActuelle > 1;
        public bool APageSuivante => PageActuelle < TotalPages;

        private ListePaginee(List<T> elements, int total, int page, int taillePage)
        {
            PageActuelle = page;
            TaillePage = taillePage;
            TotalElements = total;
            TotalPages = Math.Max(1, (int)Math.Ceiling(total / (double)taillePage));
            AddRange(elements);
        }

        public static async Task<ListePaginee<T>> CreerAsync(IQueryable<T> source, int page, int taillePage)
        {
            var total = await source.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)taillePage));
            page = Math.Clamp(page, 1, totalPages);
            var elements = await source.Skip((page - 1) * taillePage).Take(taillePage).ToListAsync();
            return new ListePaginee<T>(elements, total, page, taillePage);
        }
    }
}
