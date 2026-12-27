namespace RessourcesHumaines.Services
{
    public interface IFichierService
    {
        string? Valider(IFormFile? fichier);
        Task<(string Chemin, long Taille)> EnregistrerAsync(IFormFile fichier, string sousDossier);
        Task<string> EnregistrerOctetsAsync(byte[] contenu, string sousDossier, string nomFichier);
        string CheminAbsolu(string cheminRelatif);
        bool Existe(string? cheminRelatif);
        void Supprimer(string? cheminRelatif);
        string TypeMime(string nomFichier);
    }

    // Gestion des fichiers des dossiers employés (upload via IFormFile).
    // Les fichiers sont stockés dans App_Data, hors de wwwroot : ils ne sont accessibles que via les contrôleurs protégés.
    public class FichierService : IFichierService
    {
        private static readonly string[] ExtensionsAutorisees = { ".pdf", ".jpg", ".jpeg", ".png" };
        private readonly string _racine;
        private readonly long _tailleMax;

        public FichierService(IWebHostEnvironment env, IConfiguration config)
        {
            _racine = Path.Combine(env.ContentRootPath, config["Stockage:Dossier"] ?? "App_Data");
            _tailleMax = config.GetValue<long?>("Stockage:TailleMaxOctets") ?? 5 * 1024 * 1024;
            Directory.CreateDirectory(_racine);
        }

        public string? Valider(IFormFile? fichier)
        {
            if (fichier == null || fichier.Length == 0)
                return "Veuillez sélectionner un fichier.";

            if (fichier.Length > _tailleMax)
                return $"Le fichier dépasse la taille maximale autorisée ({_tailleMax / (1024 * 1024)} Mo).";

            var extension = Path.GetExtension(fichier.FileName).ToLowerInvariant();
            if (!ExtensionsAutorisees.Contains(extension))
                return "Format non autorisé. Formats acceptés : PDF, JPG, PNG.";

            // Vérification de la signature binaire du fichier (évite un .exe renommé en .pdf)
            using var flux = fichier.OpenReadStream();
            var entete = new byte[8];
            var lus = flux.Read(entete, 0, entete.Length);
            bool signatureOk = extension switch
            {
                ".pdf" => lus >= 4 && entete[0] == 0x25 && entete[1] == 0x50 && entete[2] == 0x44 && entete[3] == 0x46,
                ".png" => lus >= 4 && entete[0] == 0x89 && entete[1] == 0x50 && entete[2] == 0x4E && entete[3] == 0x47,
                _ => lus >= 3 && entete[0] == 0xFF && entete[1] == 0xD8 && entete[2] == 0xFF
            };
            return signatureOk ? null : "Le contenu du fichier ne correspond pas à son extension.";
        }

        public async Task<(string Chemin, long Taille)> EnregistrerAsync(IFormFile fichier, string sousDossier)
        {
            var dossier = Path.Combine(_racine, sousDossier);
            Directory.CreateDirectory(dossier);

            var extension = Path.GetExtension(fichier.FileName).ToLowerInvariant();
            var nomUnique = $"{Guid.NewGuid():N}{extension}";
            var cheminComplet = Path.Combine(dossier, nomUnique);

            await using (var sortie = new FileStream(cheminComplet, FileMode.Create))
            {
                await fichier.CopyToAsync(sortie);
            }

            return (Path.Combine(sousDossier, nomUnique).Replace('\\', '/'), fichier.Length);
        }

        public async Task<string> EnregistrerOctetsAsync(byte[] contenu, string sousDossier, string nomFichier)
        {
            var dossier = Path.Combine(_racine, sousDossier);
            Directory.CreateDirectory(dossier);
            await File.WriteAllBytesAsync(Path.Combine(dossier, nomFichier), contenu);
            return Path.Combine(sousDossier, nomFichier).Replace('\\', '/');
        }

        public string CheminAbsolu(string cheminRelatif)
        {
            var complet = Path.GetFullPath(Path.Combine(_racine, cheminRelatif));
            // Protection contre les chemins du type ../../
            if (!complet.StartsWith(Path.GetFullPath(_racine), StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Chemin de fichier invalide.");
            return complet;
        }

        public bool Existe(string? cheminRelatif) =>
            !string.IsNullOrWhiteSpace(cheminRelatif) && File.Exists(CheminAbsolu(cheminRelatif));

        public void Supprimer(string? cheminRelatif)
        {
            if (Existe(cheminRelatif)) File.Delete(CheminAbsolu(cheminRelatif!));
        }

        public string TypeMime(string nomFichier) => Path.GetExtension(nomFichier).ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            _ => "application/octet-stream"
        };
    }
}
