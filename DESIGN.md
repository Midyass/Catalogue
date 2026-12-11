# Axone Gaming

Axone est une boutique marocaine de matériel pour PC de jeu. Le parcours commence dans `/Home`. La boutique se trouve dans `/Produits?mode=boutique` et la vue d’ensemble de la gestion dans `/Produits?vue=synthese`. La route par défaut du projet de cours ouvre la gestion des produits.

## Identité et mise en page

La boutique utilise Manrope, hébergée localement, un fond blanc, du bleu cobalt `#2349B6` pour les actions et une barre de navigation bleu nuit `#162640`. La couverture associe le nom, le prix et la photographie d’une carte graphique de la base. Les fiches gardent leurs références constructeur en entier et présentent les prix en MAD au format français. Le contrôle d’achat précise « Ajouter au panier ».

L’accueil regroupe les familles par usage. Chaque catégorie disponible a un lien vers son assortiment. Les collections se parcourent par défilement natif, au clavier, au toucher ou avec les flèches. Une famille qui ne contient qu’un article présente une fiche horizontale avec photo, prix et bouton. Sur ordinateur, ce format laisse aussi lire le descriptif et les principales caractéristiques. Le répertoire des marques se construit avec les produits disponibles.

## Photographies

Chaque fiche pointe vers un fichier WebP local de 1 060 × 1 060 px dans `Catalogue.Web/wwwroot/images/products/`. Le fond blanc, les marges et le cadrage sont harmonisés. Les photos de Noctua et de Sandberg proviennent de leurs supports promotionnels. Les autres crédits indiquent l’auteur et la licence de la photo sur Wikimedia Commons. Les montages des configurations utilisent uniquement des photographies des éléments indiqués dans la fiche. Le moniteur KTC est photographié de dos sur son bras VESA. Le catalogue conserve ses dimensions à l’ouverture et pendant le chargement des images. [Crédits détaillés](Catalogue.Web/wwwroot/images/products/credits.html)

## Catalogue et interactions

La description commence par une présentation, puis peut inclure une caractéristique par ligne au format `Marque : PNY` ou `Mémoire : 16 Go GDDR7`. Razor affiche les lignes structurées dans un tableau et continue d’afficher les anciennes descriptions libres. La marque vient du texte de la fiche ou d’un préfixe constructeur connu. Les lignes dont le tarif est indicatif le précisent dans la description.

Les filtres combinent le texte, la catégorie, la marque et les bornes de prix sur les fiches rendues par l’action existante. Le tri propose les deux sens pour le nom et le prix. Les critères actifs figurent dans le fragment de l’URL pour permettre le partage et le rechargement. La gestion mobile réutilise les mêmes champs dans une boîte de dialogue. Le produit, le panier et les raccourcis vers la fiche restent de vrais liens ou formulaires MVC.

Les boutons ont un état de focus visible. Les flèches apparaissent quand la collection déborde et l’animation de défilement respecte la préférence de mouvement réduit. La fenêtre de connexion est une maquette locale. Elle efface les champs à la fermeture. Le panier continue d’utiliser la session du projet.

## Administration

La navigation de gestion reste accessible sur petit écran. Les indicateurs reprennent les produits et catégories du modèle de la vue, les prix extrêmes et moyens, la répartition par prix et catégorie, ainsi que les six marques les plus représentées. Les tables associent la miniature et le nom du produit aux commandes de consultation, modification et suppression. Les formulaires conservent les liaisons MVC et la validation du projet.

## Références de conception

La navigation par familles et les configurations s’inspirent de [NextLevel PC](https://nextlevelpc.ma/) et [SetupGame](https://setupgame.ma/). Les références de périphériques et la présentation des prix en dirhams s’appuient sur [Elhaj4Gaming](https://elhaj4gaming.ma/), [Innoland](https://innoland.ma/) et [UltraPC](https://www.ultrapc.ma/). La présentation du matériel sur fond clair prend pour référence [DJI dans Awesome Design MD](https://getdesign.md/dji/design-md).

La barre latérale et les actions des listes reprennent des principes de [Shopify Admin](https://help.shopify.com/en/manual/shopify-admin), [Linear](https://linear.app/) et [shadcn/ui](https://ui.shadcn.com/examples/dashboard). La vérification visuelle a porté sur la lisibilité des photos, le cadrage de la couverture et les collections courtes. La vérification des interactions a porté sur le focus, le défilement, le redimensionnement et les commandes tactiles.
