const menuToggle = document.querySelector("[data-admin-toggle]");
const adminDesktop = window.matchMedia("(min-width: 62rem)");

function actualiserMenuAdministration() {
    const ouvert = adminDesktop.matches
        ? !document.body.classList.contains("admin-menu-closed")
        : document.body.classList.contains("admin-menu-open");
    menuToggle.setAttribute("aria-expanded", ouvert);
}

menuToggle.addEventListener("click", () => {
    document.body.classList.toggle(adminDesktop.matches ? "admin-menu-closed" : "admin-menu-open");
    actualiserMenuAdministration();
});

document.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && !adminDesktop.matches && document.body.classList.contains("admin-menu-open")) {
        document.body.classList.remove("admin-menu-open");
        actualiserMenuAdministration();
        menuToggle.focus();
    }
});

adminDesktop.addEventListener("change", actualiserMenuAdministration);
actualiserMenuAdministration();

const categoriesTable = document.querySelector("[data-category-summary]");
if (categoriesTable) {
    fetch(categoriesTable.dataset.categorySummary).then(async response => {
        if (!response.ok) return;
        const template = document.createElement("template");
        template.innerHTML = await response.text();
        const counts = new Map([...template.content.querySelectorAll("[data-category-key]")]
            .map(row => [row.dataset.categoryKey, row.dataset.count]));
        for (const link of categoriesTable.querySelectorAll("[data-category-total]")) {
            if (counts.has(link.dataset.categoryTotal)) link.textContent = counts.get(link.dataset.categoryTotal);
        }
    }).catch(() => { /* Le lien donne toujours accès aux produits de la catégorie. */ });
}

const champImage = document.querySelector("[data-image-address]");
const apercuImage = document.querySelector("[data-image-preview]");

if (champImage && apercuImage) {
    function actualiserApercu() {
        const adresse = champImage.value.trim();
        apercuImage.hidden = true;
        if (!adresse || adresse.startsWith("//") || adresse.includes("\\")) {
            apercuImage.removeAttribute("src");
            return;
        }

        try {
            const chemin = adresse.startsWith("~/") ? adresse.slice(1) : adresse;
            const url = new URL(chemin, window.location.origin + "/");
            if (url.protocol === "https:" || url.protocol === "http:") {
                apercuImage.src = url.href;
                if (apercuImage.complete && apercuImage.naturalWidth > 0) {
                    apercuImage.hidden = false;
                }
            } else {
                apercuImage.removeAttribute("src");
            }
        } catch {
            apercuImage.removeAttribute("src");
        }
    }

    apercuImage.addEventListener("load", () => { apercuImage.hidden = false; });
    apercuImage.addEventListener("error", () => { apercuImage.hidden = true; });
    champImage.addEventListener("change", actualiserApercu);
    actualiserApercu();
}
