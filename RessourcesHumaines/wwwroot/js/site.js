// ===== RH Manager — scripts communs =====
document.addEventListener("DOMContentLoaded", function () {
    // Menu latéral sur mobile
    const sidebar = document.getElementById("sidebar");
    document.querySelectorAll("[data-toggle-sidebar]").forEach(function (btn) {
        btn.addEventListener("click", function () { sidebar && sidebar.classList.toggle("open"); });
    });

    // Fermeture automatique des notifications
    document.querySelectorAll(".alert-auto").forEach(function (el) {
        setTimeout(function () {
            if (window.bootstrap) bootstrap.Alert.getOrCreateInstance(el).close();
        }, 5000);
    });

    // Animation des compteurs (tableau de bord)
    document.querySelectorAll("[data-count]").forEach(function (el) {
        const cible = parseFloat(el.dataset.count) || 0;
        const duree = 900;
        const debut = performance.now();
        const format = new Intl.NumberFormat("fr-FR", { maximumFractionDigits: 0 });
        function etape(t) {
            const p = Math.min((t - debut) / duree, 1);
            const ease = 1 - Math.pow(1 - p, 3);
            el.textContent = format.format(cible * ease);
            if (p < 1) requestAnimationFrame(etape);
        }
        requestAnimationFrame(etape);
    });

    // Confirmation avant les actions sensibles
    document.querySelectorAll("form[data-confirm]").forEach(function (form) {
        form.addEventListener("submit", function (e) {
            if (!confirm(form.dataset.confirm)) e.preventDefault();
        });
    });

    // Infobulles Bootstrap
    if (window.bootstrap) {
        document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(function (el) { new bootstrap.Tooltip(el); });
    }
});
