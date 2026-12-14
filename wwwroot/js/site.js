(function () {
    'use strict';

    var reduireMouvement = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    var ecran = document.getElementById('chargement');
    var demarre = false;

    // Écran de chargement : on le fait disparaître en fondu, puis on le retire de la page.
    function retirerEcranChargement() {
        if (!ecran) { return; }
        var element = ecran;
        ecran = null;
        element.classList.add('chargement--termine');
        window.setTimeout(function () { element.remove(); }, 600);
    }

    // Animations à l'apparition des éléments (bibliothèque AOS).
    function demarrerAnimations() {
        if (demarre) { return; }
        demarre = true;
        if (window.AOS) {
            window.AOS.init({
                duration: 600,
                easing: 'ease-in-out',
                once: true,
                mirror: false,
                disable: reduireMouvement
            });
        }
    }

    function pageChargee() {
        retirerEcranChargement();
        demarrerAnimations();
    }

    if (document.readyState === 'complete') {
        pageChargee();
    } else {
        window.addEventListener('load', pageChargee);
        // Sécurité : si un élément met trop de temps à charger, on libère quand même la page.
        window.setTimeout(pageChargee, 6000);
    }

    // Bouton « Revenir en haut de la page ».
    var remonter = document.getElementById('remonter');
    if (remonter) {
        var majBouton = function () {
            remonter.classList.toggle('actif', window.scrollY > 100);
        };
        window.addEventListener('scroll', majBouton, { passive: true });
        remonter.addEventListener('click', function (evenement) {
            evenement.preventDefault();
            window.scrollTo({ top: 0, behavior: reduireMouvement ? 'auto' : 'smooth' });
        });
        majBouton();
    }

    // Menu sur téléphone : bouton « hamburger ».
    var boutonMenu = document.getElementById('menu-bouton');
    var menu = document.getElementById('menu-principal');
    if (boutonMenu && menu) {
        var basculerMenu = function (ouvrir) {
            menu.classList.toggle('ouvert', ouvrir);
            document.body.classList.toggle('menu-ouvert', ouvrir);
            boutonMenu.setAttribute('aria-expanded', ouvrir ? 'true' : 'false');
            boutonMenu.setAttribute('aria-label', ouvrir ? 'Fermer le menu' : 'Ouvrir le menu');
        };

        boutonMenu.addEventListener('click', function () {
            var ouvrir = !menu.classList.contains('ouvert');
            basculerMenu(ouvrir);
            if (ouvrir) {
                var premierLien = menu.querySelector('a');
                if (premierLien) { premierLien.focus(); }
            }
        });

        // Un clic sur le fond assombri ou sur un lien ferme le menu.
        menu.addEventListener('click', function (evenement) {
            if (evenement.target === menu || evenement.target.closest('a')) {
                basculerMenu(false);
            }
        });

        // La touche Échap ferme le menu et rend le focus au bouton.
        document.addEventListener('keydown', function (evenement) {
            if (evenement.key === 'Escape' && menu.classList.contains('ouvert')) {
                basculerMenu(false);
                boutonMenu.focus();
            }
        });

        // Si la fenêtre redevient large (rotation, redimensionnement), on referme le menu.
        window.matchMedia('(min-width: 901px)').addEventListener('change', function (evenement) {
            if (evenement.matches) { basculerMenu(false); }
        });
    }
})();