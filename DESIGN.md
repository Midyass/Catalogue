# Circuit

Circuit présente du matériel informatique, mobile et audio en français. L’acheteur doit pouvoir passer d’une famille de produits à une fiche, puis au panier. Circuit Gestion aide à trouver et modifier une référence.

## Direction visuelle

La référence DJI du répertoire Awesome Design MD inspire la place accordée à la photographie de produit. Circuit conserve son propre signe, ses photos locales et son accent terre cuite. Le grand visuel d’accueil illustre un usage. Seules les photos issues des fiches représentent un article proposé.

Référence de conception : [DJI dans Awesome Design MD](https://getdesign.md/dji/design-md).

## Fondations

| Élément | Boutique | Gestion |
| --- | --- | --- |
| Surfaces | Ivoire #f8f7f3, blanc pour les photos, encre #232321 en couverture | Fond gris clair #f3f5f7, panneaux blancs, navigation bleu nuit #182637 |
| Actions | Terre cuite #a93620, survol #832816 | Bleu #234a75, survol #183653 |
| Texte | Encre #191918, secondaire #555853 | Ardoise #1a2432, secondaire #526073 |
| Typographie | Bahnschrift pour les titres, Aptos ou Segoe UI pour la lecture | Police de lecture, chiffres tabulaires pour les prix et les indicateurs |
| Mesures | Trame de 12 colonnes, largeur plafonnée à 84 rem, retraits fluides | Barre latérale de 14,5 rem et zone de travail fluide |

Les variables de shared.css règlent les espacements par pas de 8 px, les rayons de 6 et 10 px et les transitions de 160 ms. Les styles de chaque interface restent dans shop.css et admin.css.

## Composants

- L’en-tête propose la recherche par nom ou description, la boutique, le compte de démonstration et le nombre d’unités dans le panier. Sur téléphone, la navigation se replie et le panier reste accessible.
- Une carte présente une photographie cadrée en entier, la catégorie, le nom, le prix en MAD, les avis et deux actions distinctes. Le choix éditorial de l’accueil échantillonne les catégories présentes. La collection défile au doigt, au clavier ou avec ses flèches.
- Les champs ont un libellé visible ou accessible, un contour de focus et des erreurs à proximité. Les boutons principaux sont pleins. Les actions secondaires sont bordées. Le rouge est réservé aux erreurs et aux confirmations de suppression.
- Le tableau de bord utilise des comptages et prix du catalogue complet. Les barres ont un libellé et une valeur numérique. Les tables se réorganisent sur téléphone et conservent leurs actions.
- Les interactions privilégient le défilement natif, le focus immédiat et les transitions courtes. Les préférences de mouvement réduit sont respectées.

## Données et périmètre de démonstration

Le panier utilise la session MVC existante et ses prix calculés côté serveur. Les aperçus de connexion, de récupération de mot de passe et de commande sont locaux à la page. Ils ne recueillent aucun identifiant et ne créent aucune commande. Les produits ne disposent ni de date d’ajout ni de suivi de stock. L’accueil et la gestion identifient donc les sélections par catégorie ou par nom.
