// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// JavaScript global pour GestionRH

(function () {
    // Initialisation automatique des toasts Bootstrap
    document.addEventListener("DOMContentLoaded", function () {
        const toastElements = document.querySelectorAll(".toast.app-toast");
        toastElements.forEach(function (toastEl) {
            const toast = new bootstrap.Toast(toastEl);
            toast.show();
        });

        // Gestion des confirmations via modal Bootstrap (attribut data-modal-confirm sur les formulaires)
        (function configureModalConfirmations() {
            const confirmModalElement = document.getElementById("globalConfirmModal");
            if (!confirmModalElement) {
                return;
            }

            const modal = new bootstrap.Modal(confirmModalElement);
            const messageElement = document.getElementById("globalConfirmModalMessage");
            const confirmButton = document.getElementById("globalConfirmModalConfirmButton");

            let pendingForm = null;

            document.body.addEventListener("submit", function (event) {
                const form = event.target;
                if (!(form instanceof HTMLFormElement)) return;

                const needsModalConfirm = form.getAttribute("data-modal-confirm");
                if (!needsModalConfirm) {
                    return;
                }

                // Empêche l’envoi immédiat pour afficher la modale
                event.preventDefault();
                event.stopPropagation();

                pendingForm = form;

                const customMessage = form.getAttribute("data-modal-message");
                const customTitle = form.getAttribute("data-modal-title");

                if (messageElement && customMessage) {
                    messageElement.textContent = customMessage;
                }

                const titleElement = confirmModalElement.querySelector(".modal-title");
                if (titleElement && customTitle) {
                    titleElement.textContent = customTitle;
                }

                modal.show();
            });

            if (confirmButton) {
                confirmButton.addEventListener("click", function () {
                    if (pendingForm) {
                        const formToSubmit = pendingForm;
                        pendingForm = null;
                        modal.hide();
                        formToSubmit.submit();
                    }
                });
            }
        })();
    });

    // Gestion d’un overlay de chargement global (optionnel, activable depuis les vues)
    window.GestionRH = window.GestionRH || {};

    window.GestionRH.showGlobalLoading = function () {
        const overlay = document.getElementById("globalLoadingOverlay");
        if (overlay) {
            overlay.classList.remove("d-none");
        }
    };

    window.GestionRH.hideGlobalLoading = function () {
        const overlay = document.getElementById("globalLoadingOverlay");
        if (overlay) {
            overlay.classList.add("d-none");
        }
    };
})();
