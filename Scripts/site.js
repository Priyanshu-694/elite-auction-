// Elite Auctions - Core Site Interactivity
document.addEventListener('DOMContentLoaded', function () {
    // Mobile navigation toggle
    var toggleBtn = document.getElementById('mobileNavToggle');
    var navLinks = document.getElementById('navLinksMenu');

    if (toggleBtn && navLinks) {
        toggleBtn.addEventListener('click', function () {
            navLinks.classList.toggle('show');
        });
    }

    // Auto-dismiss alerts after 5 seconds if marked with auto-dismiss
    var autoAlerts = document.querySelectorAll('.alert-dismissible');
    autoAlerts.forEach(function (alert) {
        setTimeout(function () {
            alert.style.transition = 'opacity 0.5s ease';
            alert.style.opacity = '0';
            setTimeout(function () { alert.remove(); }, 500);
        }, 5000);
    });
});
