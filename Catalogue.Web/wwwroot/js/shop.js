document.querySelectorAll("[data-quantity-selector]").forEach((selector) => {
    const field = selector.querySelector("input");
    selector.querySelectorAll("button[data-step]").forEach((button) => {
        button.addEventListener("click", () => {
            if (!field.value || !field.validity.valid) {
                field.value = field.min;
                return;
            }

            if (button.dataset.step === "up") {
                field.stepUp();
            } else {
                field.stepDown();
            }
        });
    });
});

document.querySelectorAll("[data-dialog]").forEach(button => {
    button.addEventListener("click", () => document.getElementById(button.dataset.dialog).showModal());
});

document.querySelectorAll(".shop-dialog").forEach(dialog => {
    dialog.querySelectorAll("[data-close]").forEach(button => {
        button.addEventListener("click", () => dialog.close());
    });
});

const compte = document.getElementById("compte");
const password = compte.querySelector("[type=password]");
const reveal = compte.querySelector("[data-password]");
function afficherMotDePasse(visible) {
    password.type = visible ? "text" : "password";
    reveal.textContent = visible ? "Masquer" : "Afficher";
    reveal.setAttribute("aria-pressed", String(visible));
}
reveal.addEventListener("click", () => afficherMotDePasse(password.type === "password"));
compte.querySelectorAll("[data-account-message]").forEach(button => {
    button.addEventListener("click", () => {
        compte.querySelector("[role=status]").textContent = button.dataset.accountMessage;
    });
});
function effacerApercu() {
    compte.querySelectorAll("input").forEach(input => {
        if (input.type === "checkbox") input.checked = false;
        else input.value = "";
    });
    afficherMotDePasse(false);
    compte.querySelector("[role=status]").textContent = "";
}
compte.addEventListener("close", effacerApercu);
window.addEventListener("pagehide", effacerApercu);

// Les actions Accueil et Details ne fournissent pas de liste de produits.
// Réutiliser les cartes de la boutique conserve les prix, les liens et les formulaires MVC.
async function lireBoutique(url) {
    const response = await fetch(url);
    if (!response.ok) throw new Error("Catalogue indisponible");
    const template = document.createElement("template");
    template.innerHTML = await response.text();
    return template.content;
}

function activerCollection(section) {
    const rail = section.querySelector(".collection-rail");
    const [precedent, suivant] = section.querySelectorAll("[data-direction]");
    function actualiser() {
        precedent.disabled = rail.scrollLeft <= 2;
        suivant.disabled = rail.scrollLeft + rail.clientWidth >= rail.scrollWidth - 2;
    }
    for (const bouton of [precedent, suivant]) {
        bouton.addEventListener("click", () => {
            const distance = rail.children.length > 1 ? rail.children[1].offsetLeft - rail.children[0].offsetLeft : rail.clientWidth;
            rail.scrollBy({left: Number(bouton.dataset.direction) * distance, behavior: matchMedia("(prefers-reduced-motion: reduce)").matches ? "instant" : "smooth"});
        });
    }
    rail.addEventListener("scroll", actualiser, { passive: true });
    new ResizeObserver(actualiser).observe(rail);
    actualiser();
}

const accueil = document.querySelector("[data-home-collection]");
const filtres = document.querySelector(".catalogue-options");
if (filtres) {
    const petitEcran = matchMedia("(max-width: 47.99rem)");
    const adapterFiltres = () => { filtres.open = !petitEcran.matches; };
    petitEcran.addEventListener("change", adapterFiltres);
    adapterFiltres();
}
if (accueil) {
    lireBoutique(accueil.dataset.homeCollection).then(fragment => {
        const categories = [...fragment.querySelectorAll("#univers a")].slice(1);
        const cartes = [...fragment.querySelectorAll(".product-grid .product-card")];
        const navigation = accueil.querySelector("[data-home-categories]");
        if (categories.length) navigation.replaceChildren(...categories);
        const groupes = new Set();
        const selection = cartes.filter(carte => {
            if (groupes.has(carte.dataset.category)) return false;
            groupes.add(carte.dataset.category);
            return true;
        });
        const autres = cartes.filter(carte => !selection.includes(carte));
        if (selection.length && autres.length) {
            const section = accueil.querySelector("[data-featured]");
            section.querySelector(".collection-rail").append(...selection);
            section.hidden = false;
            activerCollection(section);
        }
        accueil.querySelector("[data-home-grid]").append(...(autres.length ? autres : cartes).slice(0, 8));
        if (!cartes.length) accueil.querySelector("[role=status]").textContent = "Le catalogue est vide.";
    }).catch(() => {
        accueil.querySelector("[role=status]").textContent = "Impossible de charger la sélection. Retrouvez les produits avec le lien « Tout voir ».";
    });
}

const similaires = document.querySelector("[data-related]");
if (similaires) {
    lireBoutique(similaires.dataset.related).then(fragment => {
        const cartes = [...fragment.querySelectorAll(".product-card")].filter(carte => carte.dataset.id !== similaires.dataset.current);
        if (cartes.length) similaires.querySelector(".product-grid").append(...cartes.slice(0, 4));
        else similaires.hidden = true;
    }).catch(() => { /* Le lien vers la catégorie reste utilisable. */ });
}
