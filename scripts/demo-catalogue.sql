-- Appliquer d'abord la migration CatalogueDbContext dans la base cible.
-- Les lignes existantes sont conservées, y compris les fiches modifiées.
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Demo TABLE (
    Categorie nvarchar(100) NOT NULL,
    Nom nvarchar(100) NOT NULL,
    Description nvarchar(1000) NOT NULL,
    Prix decimal(12, 2) NOT NULL,
    Image nvarchar(260) NOT NULL,
    PRIMARY KEY (Categorie, Nom)
);

INSERT INTO @Demo (Categorie, Nom, Description, Prix, Image)
VALUES
    (N'Accessoires', N'Apple Pencil (2e génération)',
     N'Stylet pour iPad compatibles, sensible à la pression et à l’inclinaison. La fixation magnétique assure son rangement et sa recharge sur le côté de l’iPad.',
     1090.00, N'/images/products/apple-pencil-2.webp'),
    (N'Accessoires', N'Google Chromecast (3e génération)',
     N'Lecteur multimédia compact à brancher sur une entrée HDMI. Il permet de lancer du contenu depuis les applications compatibles d’un téléphone, d’une tablette ou d’un ordinateur.',
     349.00, N'/images/products/google-chromecast-3.webp'),
    (N'Accessoires', N'Logitech C922 Pro Stream',
     N'Webcam USB pour les visioconférences et la diffusion vidéo, avec capture Full HD à 30 images par seconde et mise au point automatique.',
     790.00, N'/images/products/logitech-c922.webp'),
    (N'Accessoires', N'Raspberry Pi 4 Model B',
     N'Carte micro-ordinateur pour les projets de programmation, de domotique ou de multimédia. Elle dispose de ports USB, d’une connexion Ethernet et de deux sorties micro-HDMI.',
     690.00, N'/images/products/raspberry-pi-4-model-b.webp'),
    (N'Audio', N'Apple AirPods Pro (1re génération)',
     N'Écouteurs intra-auriculaires sans fil avec réduction active du bruit, mode Transparence et embouts en silicone. Le boîtier sert au rangement et à la recharge.',
     1350.00, N'/images/products/apple-airpods-pro.webp'),
    (N'Audio', N'Bose QuietComfort 35 II',
     N'Casque circum-aural Bluetooth avec réduction active du bruit. Ses coussinets enveloppants et sa conception pliable conviennent aux trajets et aux longues écoutes.',
     1790.00, N'/images/products/bose-quietcomfort-35-ii.webp'),
    (N'Audio', N'JBL Flip 3',
     N'Enceinte Bluetooth portable au format cylindrique. Son revêtement résiste aux éclaboussures et son format compact se prête à l’écoute nomade.',
     590.00, N'/images/products/jbl-flip-3.webp'),
    (N'Audio', N'Sony MDR-7506',
     N'Casque de monitoring filaire à conception fermée, conçu pour la prise de son et le montage audio. Son arceau pliable facilite le transport.',
     1090.00, N'/images/products/sony-mdr-7506.webp'),
    (N'Claviers et souris', N'Apple Magic Keyboard (configuration UK)',
     N'Clavier Bluetooth mince avec touches à profil bas et batterie rechargeable. La disposition britannique QWERTY convient aux utilisateurs habitués à cette configuration.',
     790.00, N'/images/products/apple-magic-keyboard-uk.webp'),
    (N'Claviers et souris', N'Logitech G502 Proteus Core',
     N'Souris de jeu filaire équipée d’un capteur optique, de boutons programmables et d’un système de poids amovibles pour ajuster la prise en main.',
     490.00, N'/images/products/logitech-g502-proteus-core.webp'),
    (N'Claviers et souris', N'Logitech M185',
     N'Souris sans fil compacte avec nano-récepteur USB. Sa forme convient à la bureautique quotidienne et se transporte facilement avec un ordinateur portable.',
     169.00, N'/images/products/logitech-m185.webp'),
    (N'Claviers et souris', N'Microsoft Natural Ergonomic Keyboard 4000',
     N'Clavier USB filaire doté d’une disposition divisée et d’un repose-poignets intégré. Il offre un pavé numérique et des commandes dédiées pour le travail au bureau.',
     449.00, N'/images/products/microsoft-natural-keyboard-4000.webp'),
    (N'Écrans', N'Apple Studio Display 27″',
     N'Moniteur de 27 pouces doté d’une dalle Retina 5K, d’une caméra intégrée et de haut-parleurs. La connexion Thunderbolt permet de relier un Mac compatible avec un seul câble.',
     9490.00, N'/images/products/apple-studio-display.webp'),
    (N'Écrans', N'Dell UltraSharp 2405FPW',
     N'Écran de bureau de 24 pouces au format 16:10. Sa définition de 1 920 × 1 200 pixels offre de l’espace vertical pour les documents, et son pied pivote en mode portrait.',
     890.00, N'/images/products/dell-ultrasharp-2405fpw.webp'),
    (N'Écrans', N'LG Flatron LCD 563LE',
     N'Écran LCD compact de 15 pouces au format 4:3. Sa connectique VGA permet de l’utiliser sur un poste secondaire ou avec du matériel bureautique plus ancien.',
     390.00, N'/images/products/lg-flatron-563le.webp'),
    (N'Écrans', N'Samsung SyncMaster S19A300B',
     N'Moniteur LED de bureau de 18,5 pouces, au format large. Son encombrement réduit convient à un petit espace de travail ou à un poste secondaire.',
     690.00, N'/images/products/samsung-syncmaster-sa300.webp'),
    (N'Ordinateurs portables', N'Apple MacBook Air 13″ (M1, 2020)',
     N'Ordinateur portable de 13 pouces doté de la puce Apple M1 et d’un écran Retina. Sa conception sans ventilateur convient au travail nomade et aux usages bureautiques.',
     6490.00, N'/images/products/apple-macbook-air-m1.webp'),
    (N'Ordinateurs portables', N'ASUS ZenBook UX31E',
     N'Ultraportable de 13,3 pouces à châssis en aluminium, pensé pour les déplacements et la bureautique légère. Son format se glisse facilement dans un sac.',
     1890.00, N'/images/products/asus-zenbook-ux31e.webp'),
    (N'Ordinateurs portables', N'Dell XPS 13 9370',
     N'Ultraportable de 13,3 pouces au châssis compact et aux bords d’écran fins. Ses ports USB-C permettent de connecter un écran ou une station d’accueil compatible.',
     4290.00, N'/images/products/dell-xps-13-9370.webp'),
    (N'Ordinateurs portables', N'Lenovo ThinkPad T480',
     N'Portable professionnel de 14 pouces avec clavier ThinkPad et pointeur TrackPoint. La connectique comprend des ports USB-A, USB-C et HDMI pour les périphériques du bureau.',
     3290.00, N'/images/products/lenovo-thinkpad-t480.webp'),
    (N'Smartphones', N'Apple iPhone 12 mini',
     N'iPhone compact doté d’un écran OLED Super Retina XDR et d’une puce A14 Bionic. Il associe la 5G à un double appareil photo grand-angle et ultra grand-angle.',
     2990.00, N'/images/products/apple-iphone-12-mini.webp'),
    (N'Smartphones', N'Google Pixel 7',
     N'Smartphone Android équipé de la puce Google Tensor G2 et d’un écran OLED de 6,3 pouces. Son double appareil photo propose un objectif principal et un ultra grand-angle.',
     3490.00, N'/images/products/google-pixel-7.webp'),
    (N'Smartphones', N'Samsung Galaxy S10 5G',
     N'Smartphone Samsung doté d’un écran Dynamic AMOLED de 6,7 pouces. Il prend en charge la 5G et combine un grand-angle, un ultra grand-angle et un téléobjectif.',
     2190.00, N'/images/products/samsung-galaxy-s10-5g.webp'),
    (N'Smartphones', N'Samsung Galaxy S21 Ultra 5G',
     N'Smartphone à grand écran AMOLED avec taux de rafraîchissement jusqu’à 120 Hz. Le bloc photo intègre plusieurs focales, dont deux téléobjectifs pour les sujets éloignés.',
     3990.00, N'/images/products/samsung-galaxy-s21-ultra.webp');

BEGIN TRANSACTION;

INSERT INTO dbo.Categories (Name)
SELECT DISTINCT d.Categorie
FROM @Demo AS d
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Categories AS c WITH (UPDLOCK, HOLDLOCK)
    WHERE c.Name = d.Categorie
);

-- Résoudre les identifiants locaux, même si le catalogue contient déjà des catégories.
INSERT INTO dbo.Produits (Name, Description, Prix, Image, CategorieId, IdCategorie)
SELECT d.Nom, d.Description, d.Prix, d.Image, categorie.Id, categorie.Id
FROM @Demo AS d
CROSS APPLY (
    SELECT MIN(c.Id) AS Id FROM dbo.Categories AS c WHERE c.Name = d.Categorie
) AS categorie
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Produits AS p WITH (UPDLOCK, HOLDLOCK)
    WHERE p.Image = d.Image
       OR (p.Name = d.Nom AND COALESCE(p.CategorieId, p.IdCategorie) = categorie.Id)
);

COMMIT TRANSACTION;
