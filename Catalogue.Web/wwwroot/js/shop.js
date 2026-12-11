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

document.querySelectorAll("[data-dialog]").forEach((button) => {
  button.addEventListener("click", () =>
    document.getElementById(button.dataset.dialog).showModal(),
  );
});

document.querySelectorAll(".shop-dialog").forEach((dialog) => {
  dialog.querySelectorAll("[data-close]").forEach((button) => {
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
reveal.addEventListener("click", () =>
  afficherMotDePasse(password.type === "password"),
);
compte.querySelectorAll("[data-account-message]").forEach((button) => {
  button.addEventListener("click", () => {
    compte.querySelector("[role=status]").textContent =
      button.dataset.accountMessage;
  });
});
function effacerApercu() {
  compte.querySelectorAll("input").forEach((input) => {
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
    section.querySelector(".rail-controls").hidden =
      rail.scrollWidth <= rail.clientWidth + 2;
    precedent.disabled = rail.scrollLeft <= 2;
    suivant.disabled =
      rail.scrollLeft + rail.clientWidth >= rail.scrollWidth - 2;
  }
  for (const bouton of [precedent, suivant]) {
    bouton.addEventListener("click", () => {
      const distance =
        rail.children.length > 1
          ? rail.children[1].offsetLeft - rail.children[0].offsetLeft
          : rail.clientWidth;
      rail.scrollBy({
        left: Number(bouton.dataset.direction) * distance,
        behavior: matchMedia("(prefers-reduced-motion: reduce)").matches
          ? "instant"
          : "smooth",
      });
    });
  }
  rail.addEventListener("scroll", actualiser, { passive: true });
  new ResizeObserver(actualiser).observe(rail);
  actualiser();
}

const toggle = document.querySelector("[data-shop-toggle]");
toggle.addEventListener("click", () => {
  const open = document.getElementById("shop-menu").classList.toggle("open");
  toggle.setAttribute("aria-expanded", String(open));
});
const filterPanel = document.querySelector(".catalog-filter");
if (filterPanel) {
  const mobile = matchMedia("(max-width: 800px)");
  const dialog = document.getElementById("filtres-mobile");
  const form = filterPanel.querySelector("form");
  const trigger = document.querySelector(".catalog-trigger");
  filterPanel.classList.add("enhanced");
  function placeFilters() {
    if (dialog.open) dialog.close();
    (mobile.matches ? dialog : filterPanel).append(form);
    trigger.hidden = !mobile.matches;
  }
  mobile.addEventListener("change", placeFilters);
  placeFilters();
}

const catalogueHome = document.querySelector("[data-home-collection]");
const categoryIcons = {
  "PC Gamer": "tower",
  "Setup Complet": "setup",
  "Claviers Gaming": "keyboard",
  "Souris Gaming": "mouse",
  "Écrans Gaming": "monitor",
  Manettes: "pad",
  "Casques Gaming": "audio",
  "Tapis de souris": "mat",
  "Stockage SSD": "drive",
  Processeurs: "cpu",
  "Cartes graphiques": "gpu",
  "Cartes mères": "board",
  "Mémoire RAM": "ram",
  "Boîtiers PC": "tower",
  Alimentations: "power",
  Refroidissement: "fan",
  "Équipement streaming": "mic",
  "Packs périphériques": "bundle",
};

function fragmentLien(url, valeurs) {
  const cible = new URL(url, document.baseURI);
  cible.hash = new URLSearchParams(valeurs).toString();
  return cible.href;
}

if (catalogueHome) {
  lireBoutique(catalogueHome.dataset.homeCollection)
    .then((fragment) => {
      const cards = [...fragment.querySelectorAll(".product-card")];
      const vedette = cards.find(
        (c) =>
          c.dataset.familyName === "Cartes graphiques" &&
          c.querySelector("img"),
      );
      if (vedette) {
        const link = vedette.querySelector(".card-photo").cloneNode(true);
        link.className = "cover-link";
        link.querySelector("img").loading = "eager";
        const caption = document.createElement("span");
        caption.className = "cover-caption";
        const prix = document.createElement("strong");
        prix.textContent = vedette
          .querySelector(".product-card-price")
          .textContent.trim();
        caption.append(vedette.querySelector("h3").textContent, prix);
        link.append(caption);
        catalogueHome.querySelector("[data-cover]").replaceChildren(link);
      }
      const categories = [...fragment.querySelectorAll("#univers a")].slice(1);
      const nav = catalogueHome.querySelector("[data-home-categories]");
      for (const link of categories) {
        const key = categoryIcons[link.textContent.trim()] || "board";
        const icon = document.createElementNS(
          "http://www.w3.org/2000/svg",
          "svg",
        );
        icon.setAttribute("aria-hidden", "true");
        const use = document.createElementNS(icon.namespaceURI, "use");
        use.setAttribute(
          "href",
          new URL(
            "gear-icons.svg",
            new URL(
              document.querySelector(".ui-icon use").getAttribute("href"),
              document.baseURI,
            ),
          ).href +
            "#" +
            key,
        );
        icon.append(use);
        link.prepend(icon);
      }
      if (categories.length) nav.replaceChildren(...categories);
      const shelves = {
        pc: ["tower-pc"],
        setup: ["setup"],
        mouse: ["mouse"],
        keyboard: ["keyboard"],
        monitor: ["monitor"],
        parts: ["cpu", "gpu", "drive", "fan", "ram", "board", "power", "tower"],
        gear: ["audio", "pad", "mat", "mic", "bundle"],
      };
      for (const shelf of catalogueHome.querySelectorAll("[data-shelf]")) {
        let products = cards.filter((card) => {
          const category = card.dataset.familyName;
          const key =
            category === "PC Gamer" ? "tower-pc" : categoryIcons[category];
          return shelves[shelf.dataset.shelf].includes(key);
        });
        if (!products.length) continue;
        if (shelf.dataset.shelf === "parts") {
          const familles = [
            ...new Set(products.map((p) => p.dataset.familyName)),
          ];
          const groupes = familles.map((f) =>
            products.filter((p) => p.dataset.familyName === f),
          );
          products = Array.from(
            { length: Math.max(...groupes.map((g) => g.length)) },
            (_, i) => groupes.flatMap((g) => (g[i] ? [g[i]] : [])),
          ).flat();
        }
        if (products.length === 1) {
          shelf.classList.add("single-collection");
          const card = products[0].cloneNode(true);
          const lines = card
            .querySelector("template")
            .content.textContent.trim()
            .split(/\r?\n/);
          const detail = document.createElement("p");
          detail.className = "feature-description";
          detail.textContent = lines[0];
          card.querySelector("h3").after(detail);
          const specs = document.createElement("dl");
          specs.className = "feature-specs";
          for (const line of lines
            .filter(
              (l) =>
                l.includes(" : ") &&
                !l.startsWith("Marque :") &&
                !l.startsWith("Tarif :"),
            )
            .slice(0, 3)) {
            const [nom, valeur] = line.split(" : ");
            const group = document.createElement("div");
            const term = document.createElement("dt");
            term.textContent = nom;
            const value = document.createElement("dd");
            value.textContent = valeur;
            group.append(term, value);
            specs.append(group);
          }
          detail.after(specs);
          shelf.querySelector(".collection-rail").append(card);
        } else
          shelf
            .querySelector(".collection-rail")
            .append(
              ...products.slice(0, 12).map((card) => card.cloneNode(true)),
            );
        shelf.hidden = false;
        activerCollection(shelf);
      }
      const brands = [
        ...new Set(
          cards
            .map((card) => card.querySelector(".maker")?.textContent)
            .filter(Boolean),
        ),
      ].sort((a, b) => a.localeCompare(b, "fr"));
      const directory = catalogueHome.querySelector("#marques");
      for (const marque of brands) {
        const link = document.createElement("a");
        link.textContent = marque;
        link.href = fragmentLien(catalogueHome.dataset.homeCollection, {
          marque,
        });
        directory.querySelector("nav").append(link);
      }
      directory.hidden = !brands.length;
      if (!cards.length)
        catalogueHome.querySelector("[role=status]").textContent =
          "Le catalogue est vide.";
    })
    .catch(() => {
      catalogueHome.querySelector("[role=status]").textContent =
        "Les collections sont indisponibles. La boutique reste accessible.";
    });
}

const similaires = document.querySelector("[data-related]");
if (similaires) {
  lireBoutique(similaires.dataset.related)
    .then((fragment) => {
      const cartes = [...fragment.querySelectorAll(".product-card")].filter(
        (carte) => carte.dataset.id !== similaires.dataset.current,
      );
      if (cartes.length)
        similaires.querySelector(".product-grid").append(...cartes.slice(0, 4));
      else similaires.hidden = true;
    })
    .catch(() => {
      /* Le lien vers la catégorie reste utilisable. */
    });
}
const facettes = document.getElementById("filtres");
if (facettes && document.querySelector(".shop-results")) {
  const url = new URL(location.href);
  const base = new URL(url);
  base.search = "?mode=boutique";
  base.hash = "";
  const champs = [
    "recherche",
    "categorieId",
    "marque",
    "minimum",
    "budget",
    "tri",
  ];
  const anciens = new URLSearchParams(url.hash.slice(1));
  let pageReduite = false;
  for (const champ of champs) {
    if (url.searchParams.get(champ)) {
      anciens.set(champ, url.searchParams.get(champ));
      pageReduite = true;
    }
  }
  if (pageReduite) {
    location.replace(fragmentLien(base, anciens));
  } else {
    const grille = document.querySelector(".shop-results .product-grid");
    const cartes = [
      ...document.querySelectorAll(".shop-results .product-card"),
    ];
    const marques = [
      ...new Set(
        cartes
          .map((c) => c.querySelector(".maker")?.textContent)
          .filter(Boolean),
      ),
    ].sort();
    marques.forEach((m) => facettes.elements.marque.add(new Option(m, m)));
    const count = document.querySelector(".results-count"),
      empty = document.querySelector(".dynamic-empty"),
      chips = document.querySelector(".filter-chips");
    const normaliser = (texte) =>
      texte
        .normalize("NFD")
        .replace(/[\u0300-\u036f]/g, "")
        .toLowerCase();
    function appliquer() {
      const valeurs = Object.fromEntries(new FormData(facettes));
      const visibles = cartes.filter((c) => {
        const desc = c.querySelector("template").content.textContent;
        const ok =
          (!valeurs.categorieId ||
            c.dataset.category === valeurs.categorieId) &&
          (!valeurs.marque ||
            c.querySelector(".maker")?.textContent === valeurs.marque) &&
          (!valeurs.minimum ||
            Number(c.dataset.price) >= Number(valeurs.minimum)) &&
          (!valeurs.budget ||
            Number(c.dataset.price) <= Number(valeurs.budget)) &&
          normaliser(c.querySelector("h3").textContent + " " + desc).includes(
            normaliser(valeurs.recherche.trim()),
          );
        c.hidden = !ok;
        return ok;
      });
      visibles.sort((a, b) => {
        if (valeurs.tri === "prix_asc" || valeurs.tri === "prix_desc")
          return (
            (Number(a.dataset.price) - Number(b.dataset.price)) *
            (valeurs.tri === "prix_desc" ? -1 : 1) ||
            a.querySelector("h3").textContent.localeCompare(b.querySelector("h3").textContent, "fr")
          );
        return (
          a
            .querySelector("h3")
            .textContent.localeCompare(
              b.querySelector("h3").textContent,
              "fr",
            ) * (valeurs.tri === "nom_desc" ? -1 : 1)
        );
      });
      if (grille) grille.append(...visibles);
      count.textContent =
        visibles.length +
        " produit" +
        (visibles.length === 1 ? " affiché" : "s affichés");
      empty.hidden = visibles.length > 0 || !cartes.length;
      const params = new URLSearchParams();
      chips.replaceChildren();
      for (const champ of champs) {
        if (!valeurs[champ]) continue;
        params.set(champ, valeurs[champ]);
        const field = facettes.elements[champ];
        const label =
          field.selectedOptions?.[0]?.textContent ||
          (champ === "minimum"
            ? "Dès " + field.value + " MAD"
            : champ === "budget"
              ? "Jusqu’à " + field.value + " MAD"
              : field.value);
        const chip = document.createElement("button");
        chip.type = "button";
        chip.textContent = label + " ×";
        chip.setAttribute("aria-label", "Retirer le filtre " + label);
        chip.addEventListener("click", () => {
          field.value = "";
          appliquer();
          field.focus();
        });
        chips.append(chip);
      }
      history.replaceState(
        null,
        "",
        params.size ? fragmentLien(base, params) : base,
      );
      document.querySelectorAll("#univers a").forEach((a) => {
        const current =
          (new URL(a.href).searchParams.get("categorieId") || "") ===
          valeurs.categorieId;
        if (current) a.setAttribute("aria-current", "true");
        else a.removeAttribute("aria-current");
      });
    }
    function relire() {
      const hash = new URLSearchParams(location.hash.slice(1));
      const ancienTri = { prixAsc: "prix_asc", prixDesc: "prix_desc", nomDesc: "nom_desc" };
      const tri = hash.get("tri");
      if (Object.hasOwn(ancienTri, tri)) hash.set("tri", ancienTri[tri]);
      champs.forEach(
        (champ) => (facettes.elements[champ].value = hash.get(champ) || ""),
      );
      appliquer();
    }
    window.addEventListener("hashchange", relire);
    facettes.addEventListener("input", appliquer);
    facettes.addEventListener("submit", (event) => {
      event.preventDefault();
      appliquer();
      document.querySelector("#filtres-mobile[open]")?.close();
    });
    facettes.addEventListener("reset", () => requestAnimationFrame(appliquer));
    document.querySelectorAll("#univers a").forEach((a) =>
      a.addEventListener("click", (e) => {
        if (e.ctrlKey || e.metaKey || e.shiftKey || e.altKey) return;
        e.preventDefault();
        facettes.elements.categorieId.value =
          new URL(a.href).searchParams.get("categorieId") || "";
        appliquer();
      }),
    );
    relire();
  }
}
const rechercheEntete = document.querySelector(".header-search");
rechercheEntete?.addEventListener("submit", (e) => {
  e.preventDefault();
  const target = new URL(rechercheEntete.action, document.baseURI);
  target.search = "?mode=boutique";
  location.assign(
    fragmentLien(target, {
      recherche: rechercheEntete.elements.recherche.value.trim(),
    }),
  );
});
