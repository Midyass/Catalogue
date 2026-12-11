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
    (N'Alimentations', N'Seasonic PRIME TX-1600 Noctua Edition', N'Une alimentation modulaire de grande puissance équipée d’un ventilateur Noctua.
Marque : Seasonic
Puissance : 1 600 W
Ventilation : Noctua NF-A12x25
Câblage : Modulaire
Tarif : Prix indicatif de démonstration', 6490, N'/images/products/seasonic-prime-tx-1600-noctua-edition.webp'),
    (N'Boîtiers PC', N'Corsair 4000D AIRFLOW Noir', N'La façade perforée laisse entrer l’air devant la carte graphique. Le panneau latéral s’ouvre pour le montage.
Marque : Corsair
Format : Moyen tour
Carte mère : ATX, micro-ATX ou mini-ITX
Couleur : Noir', 949, N'/images/products/corsair-4000d-airflow-noir.webp'),
    (N'Boîtiers PC', N'Fractal Design Focus G Bleu', N'Un châssis ATX avec façade maillée et baies avant accessibles pour une configuration personnalisée.
Marque : Fractal Design
Format : Moyen tour
Couleur : Bleu
Emplacements avant : 2 × 120 ou 140 mm', 600, N'/images/products/fractal-design-focus-g-bleu.webp'),
    (N'Cartes graphiques', N'PNY GeForce RTX 5060 Ti 16 Go OC Dual Fan', N'Une carte graphique à deux ventilateurs pour une configuration de jeu sur écran haute définition.
Marque : PNY
Mémoire : 16 Go GDDR7
Architecture : NVIDIA Blackwell
Refroidissement : Double ventilateur', 9790, N'/images/products/pny-geforce-rtx-5060-ti-16-go-oc-dual-fan.webp'),
    (N'Cartes graphiques', N'XFX Radeon RX 6750 XT 12 Go', N'Une carte Radeon à trois ventilateurs et mémoire vidéo dédiée pour le jeu en 1440p.
Marque : XFX
Mémoire : 12 Go GDDR6
Architecture : AMD RDNA 2', 4790, N'/images/products/xfx-radeon-rx-6750-xt-12-go.webp'),
    (N'Cartes mères', N'MSI MAG B550 TOMAHAWK', N'Une base ATX pour une configuration Ryzen sur plateforme AM4.
Marque : MSI
Socket : AM4
Chipset : AMD B550
Mémoire : DDR4', 1990, N'/images/products/msi-mag-b550-tomahawk.webp'),
    (N'Casques Gaming', N'Sandberg HeroBlaster USB Headset', N'Un casque de jeu filaire avec micro sur perche pour communiquer pendant les parties.
Marque : Sandberg
Connexion : USB
Format : Circum-aural
Tarif : Prix indicatif de démonstration', 279, N'/images/products/sandberg-heroblaster-usb-headset.webp'),
    (N'Claviers Gaming', N'Keychron K10', N'Le pavé numérique complète une rangée de touches de fonction sur ce clavier mécanique pleine taille.
Marque : Keychron
Format : 100 %
Connexion : Bluetooth et USB-C', 1140, N'/images/products/keychron-k10.webp'),
    (N'Claviers Gaming', N'Keychron K8 sans rétroéclairage', N'Un clavier mécanique sans pavé numérique, utilisable au câble sur le poste de jeu.
Marque : Keychron
Format : TKL
Connexion : Bluetooth et USB-C
Éclairage : Aucun
Tarif : Prix indicatif de démonstration', 990, N'/images/products/keychron-k8-sans-retroeclairage.webp'),
    (N'Claviers Gaming', N'Logitech G PRO TKL', N'Ce clavier sans pavé numérique libère de l’espace pour la souris pendant les matchs.
Marque : Logitech G
Format : TKL
Connexion : USB amovible
Disposition illustrée : QWERTY US', 1299, N'/images/products/logitech-g-pro-tkl.webp'),
    (N'Claviers Gaming', N'Sandberg IronStorm Keyboard UK', N'Un clavier de jeu grand format avec éclairage et pavé numérique.
Marque : Sandberg
Connexion : USB
Disposition : QWERTY britannique
Tarif : Prix indicatif de démonstration', 269, N'/images/products/sandberg-ironstorm-keyboard-uk.webp'),
    (N'Claviers Gaming', N'SteelSeries Apex 5', N'Le repose-poignets accompagne un clavier hybride muni d’un petit écran de contrôle.
Marque : SteelSeries
Format : Pleine taille
Touches : Hybrides à clic
Connexion : USB', 1250, N'/images/products/steelseries-apex-5.webp'),
    (N'Manettes', N'8BitDo Ultimate 2C Wireless Peach', N'Une manette sans fil aux sticks à effet Hall, avec deux boutons supplémentaires près des gâchettes.
Marque : 8BitDo
Compatibilité : Windows et Android
Couleur : Peach', 399, N'/images/products/8bitdo-ultimate-2c-wireless-peach.webp'),
    (N'Manettes', N'Microsoft Xbox Wireless Controller Carbon Black', N'Une manette Xbox à croix directionnelle hybride pour jouer sur Windows et sur console.
Marque : Microsoft
Connexion : Bluetooth, Xbox Wireless ou USB-C
Couleur : Carbon Black', 799, N'/images/products/microsoft-xbox-wireless-controller-carbon-black.webp'),
    (N'Manettes', N'Microsoft Xbox Wireless Controller Shock Blue', N'Sa coque bleue contraste avec la face arrière blanche et les gâchettes texturées.
Marque : Microsoft
Plateformes : Xbox Series et Windows
Couleur : Shock Blue', 799, N'/images/products/microsoft-xbox-wireless-controller-shock-blue.webp'),
    (N'Manettes', N'Sony DualSense Blanc', N'Les deux sticks et le pavé tactile permettent de jouer sur PS5 ou PC compatible.
Marque : Sony
Connexion : USB-C ou Bluetooth
Couleur : Blanc', 899, N'/images/products/sony-dualsense-blanc.webp'),
    (N'Manettes', N'Sony DualSense Chroma Pearl', N'La coque nacrée change de reflet selon l’angle de la lumière.
Marque : Sony
Connexion : USB-C ou Bluetooth
Couleur : Chroma Pearl', 849, N'/images/products/sony-dualsense-chroma-pearl.webp'),
    (N'Manettes', N'Sony DualSense Cobalt Blue', N'Une finition bleu cobalt sur la manette DualSense pour les jeux PC et PS5 compatibles.
Marque : Sony
Connexion : USB-C ou Bluetooth
Couleur : Cobalt Blue', 849, N'/images/products/sony-dualsense-cobalt-blue.webp'),
    (N'Manettes', N'Sony DualSense Edge', N'Des commandes arrière et des profils personnalisables pour adapter chaque touche au jeu.
Marque : Sony
Plateformes : PS5 et PC compatible
Commandes : Profils et boutons arrière', 2899, N'/images/products/sony-dualsense-edge.webp'),
    (N'Manettes', N'Sony DualSense Midnight Black', N'Une manette sans fil pour jouer sur PC ou PlayStation 5. Les fonctions avancées dépendent du jeu.
Marque : Sony
Connexion : USB-C ou Bluetooth
Couleur : Midnight Black', 899, N'/images/products/sony-dualsense-midnight-black.webp'),
    (N'Mémoire RAM', N'Crucial DDR5-4800 SO-DIMM 32 Go', N'Une barrette de 32 Go pour les emplacements SO-DIMM DDR5 des machines compactes.
Marque : Crucial
Capacité : 1 × 32 Go
Débit : 4 800 MT/s
Référence : CT32G48C40S5', 999, N'/images/products/crucial-ddr5-4800-so-dimm-32-go.webp'),
    (N'Mémoire RAM', N'HyperX FURY RGB DDR4-3200 32 Go', N'Un kit de deux barrettes de bureau à dissipateur noir et éclairage RGB.
Marque : HyperX
Capacité : 2 × 16 Go
Débit : 3 200 MT/s
Latence : CL16
Tarif : Prix indicatif de démonstration', 1199, N'/images/products/hyperx-fury-rgb-ddr4-3200-32-go.webp'),
    (N'Mémoire RAM', N'Kingston FURY Impact DDR5 SO-DIMM 32 Go', N'Une barrette de mémoire DDR5 pour un PC portable ou un mini-PC compatible.
Marque : Kingston
Capacité : 1 × 32 Go
Format : SO-DIMM
Génération : DDR5', 4499, N'/images/products/kingston-fury-impact-ddr5-so-dimm-32-go.webp'),
    (N'PC Gamer', N'ASUS ROG Ally Z1 Extreme 512 Go', N'Un PC de jeu portable sous Windows avec commandes intégrées et écran tactile.
Marque : ASUS
Processeur : AMD Ryzen Z1 Extreme
Écran : 7 pouces Full HD 120 Hz
Stockage : SSD 512 Go', 5990, N'/images/products/asus-rog-ally-z1-extreme-512-go.webp'),
    (N'PC Gamer', N'Axone Arena Esport Core i5', N'Une tour Full HD à carte graphique dédiée. La photo associe le boîtier et le processeur de la configuration.
Marque : Axone
Processeur : Intel Core i5-12400F
Carte mère : MSI PRO H610M-G DDR4
Carte graphique : GeForce RTX 4060 8 Go
Mémoire : 16 Go DDR4-3200
Stockage : Samsung 980 PRO 1 To
Boîtier : Corsair 4000D AIRFLOW
Alimentation : MSI MAG A650BN 650 W
Refroidissement : Intel Laminar RM1
Tarif : Prix indicatif de démonstration', 8490, N'/images/products/axone-arena-esport-core-i5.webp'),
    (N'PC Gamer', N'Axone Arena QHD Radeon RX 6750 XT', N'Une configuration de jeu en 1440p à mémoire double canal. Le visuel présente les composants principaux du montage.
Marque : Axone
Processeur : AMD Ryzen 5 5600X
Carte mère : MSI B550M PRO-VDH WIFI
Carte graphique : XFX RX 6750 XT 12 Go
Mémoire : 16 Go DDR4-3200
Stockage : SSD NVMe 1 To
Boîtier : Corsair 4000D AIRFLOW
Alimentation : MSI MAG A650BN 650 W
Refroidissement : AMD Wraith Stealth
Tarif : Prix indicatif de démonstration', 9790, N'/images/products/axone-arena-qhd-radeon-rx-6750-xt.webp'),
    (N'PC Gamer', N'Axone Arena Start Ryzen 5 5600G', N'Une première tour pour les jeux compétitifs peu exigeants. Le visuel réunit le boîtier et des composants de cette configuration de démonstration.
Marque : Axone
Processeur : Ryzen 5 5600G avec Radeon intégrée
Carte mère : MSI B550M PRO-VDH WIFI
Mémoire : 16 Go DDR4-3200 (2 × 8 Go)
Stockage : SSD NVMe 500 Go
Boîtier : Corsair 4000D AIRFLOW
Alimentation : MSI MAG A550BN, 550 W
Refroidissement : AMD Wraith Stealth
Tarif : Prix indicatif de démonstration', 4690, N'/images/products/axone-arena-start-ryzen-5-5600g.webp'),
    (N'PC Gamer', N'Lenovo Legion Go 8APU1 512 Go', N'Les commandes amovibles accompagnent un PC de jeu Windows avec écran tactile grand format.
Marque : Lenovo
Processeur : Ryzen Z1 Extreme
Écran : 8,8 pouces 144 Hz
Stockage : SSD 512 Go', 7980, N'/images/products/lenovo-legion-go-8apu1-512-go.webp'),
    (N'PC Gamer', N'Valve Steam Deck OLED 512 Go', N'Un PC portable de jeu sous SteamOS avec écran OLED et deux pavés tactiles.
Marque : Valve
Écran : 7,4 pouces OLED, 90 Hz
Mémoire : 16 Go LPDDR5
Stockage : SSD 512 Go', 8990, N'/images/products/valve-steam-deck-oled-512-go.webp'),
    (N'Packs périphériques', N'Sandberg Gaming Starter Kit UK', N'Les quatre périphériques essentiels d’un premier poste de jeu sont réunis dans une même boîte.
Marque : Sandberg
Contenu : Clavier, souris, casque et tapis
Disposition : QWERTY britannique
Tarif : Prix indicatif de démonstration', 349, N'/images/products/sandberg-gaming-starter-kit-uk.webp'),
    (N'Processeurs', N'AMD Ryzen 5 5600G', N'Son circuit Radeon intégré permet de monter un premier PC de jeu sans carte graphique séparée.
Marque : AMD
Socket : AM4
Cœurs / threads : 6 / 12
Mémoire : DDR4', 1399, N'/images/products/amd-ryzen-5-5600g.webp'),
    (N'Processeurs', N'AMD Ryzen 5 5600X', N'Une option six cœurs pour remettre à niveau une machine AM4 équipée d’une carte graphique dédiée.
Marque : AMD
Socket : AM4
Cœurs / threads : 6 / 12
Fréquence boost : Jusqu’à 4,6 GHz', 1599, N'/images/products/amd-ryzen-5-5600x.webp'),
    (N'Processeurs', N'AMD Ryzen 5 9600X', N'Un processeur six cœurs sur socket AM5 pour une tour de jeu évolutive. La photo montre le circuit sous le capot.
Marque : AMD
Architecture : Zen 5
Cœurs / threads : 6 / 12
Mémoire : DDR5', 2299, N'/images/products/amd-ryzen-5-9600x.webp'),
    (N'Processeurs', N'AMD Ryzen 9 5900X', N'Douze cœurs pour jouer, encoder une vidéo ou diffuser depuis la même tour AM4.
Marque : AMD
Socket : AM4
Cœurs / threads : 12 / 24
Architecture : Zen 3', 3850, N'/images/products/amd-ryzen-9-5900x.webp'),
    (N'Processeurs', N'Intel Core i5-12400F', N'Un processeur de bureau six cœurs à associer à une carte graphique dédiée.
Marque : Intel
Socket : LGA 1700
Cœurs / threads : 6 / 12
Fréquence turbo : Jusqu’à 4,4 GHz', 1199, N'/images/products/intel-core-i5-12400f.webp'),
    (N'Processeurs', N'Intel Core i5-13600K', N'L’architecture hybride répartit les tâches de jeu et les applications en arrière-plan.
Marque : Intel
Socket : LGA 1700
Cœurs : 6 Performance et 8 Efficient
Circuit graphique : Intel UHD 770', 3199, N'/images/products/intel-core-i5-13600k.webp'),
    (N'Processeurs', N'Intel Core i5-13600KF', N'Une puce à multiplicateur débloqué pour une tour de jeu avec une carte graphique dédiée.
Marque : Intel
Socket : LGA 1700
Cœurs / threads : 14 / 20
Fréquence turbo : Jusqu’à 5,1 GHz', 2899, N'/images/products/intel-core-i5-13600kf.webp'),
    (N'Refroidissement', N'Noctua NF-A12x25 PWM', N'Un ventilateur de 120 mm pour le radiateur ou le flux d’air du boîtier.
Marque : Noctua
Dimensions : 120 × 120 × 25 mm
Branchement : PWM 4 broches', 510, N'/images/products/noctua-nf-a12x25-pwm.webp'),
    (N'Refroidissement', N'Noctua NF-A14 PWM', N'Le cadre carré se fixe aux emplacements de 140 mm d’un boîtier ou d’un radiateur compatible.
Marque : Noctua
Dimensions : 140 × 140 × 25 mm
Branchement : PWM 4 broches', 450, N'/images/products/noctua-nf-a14-pwm.webp'),
    (N'Refroidissement', N'Noctua NH-D15', N'Un dissipateur double tour pour évacuer la chaleur du processeur sous charge prolongée.
Marque : Noctua
Construction : Double tour
Ventilation : 2 × NF-A15 PWM', 1399, N'/images/products/noctua-nh-d15.webp'),
    (N'Refroidissement', N'Noctua NH-D15 G2', N'Ce refroidisseur double tour de deuxième génération s’adresse aux configurations disposant d’un boîtier spacieux.
Marque : Noctua
Ventilation : 2 × NF-A14x25r G2 PWM
Caloducs : 8', 2050, N'/images/products/noctua-nh-d15-g2.webp'),
    (N'Refroidissement', N'Noctua NH-D15 chromax.black', N'La version entièrement noire du NH-D15 s’intègre dans les tours à panneau vitré.
Marque : Noctua
Construction : Double tour
Ventilation : 2 × NF-A15 PWM', 1599, N'/images/products/noctua-nh-d15-chromax-black.webp'),
    (N'Refroidissement', N'Noctua NH-D15S', N'Le décalage du radiateur libère de l’espace autour du premier emplacement PCIe.
Marque : Noctua
Construction : Double tour asymétrique
Ventilation : 1 × NF-A15 PWM', 1399, N'/images/products/noctua-nh-d15s.webp'),
    (N'Refroidissement', N'Noctua NH-D15S chromax.black', N'Un ventirad asymétrique à finition noire pour conserver le dégagement autour des composants.
Marque : Noctua
Construction : Double tour
Ventilation : 1 × NF-A15 PWM', 1449, N'/images/products/noctua-nh-d15s-chromax-black.webp'),
    (N'Refroidissement', N'Noctua NH-L9a-AM5', N'Un ventirad très bas pour assembler un PC compact sur plateforme AM5.
Marque : Noctua
Socket : AMD AM5
Hauteur : 37 mm
Tarif : Prix indicatif de démonstration', 790, N'/images/products/noctua-nh-l9a-am5.webp'),
    (N'Refroidissement', N'Noctua NH-U12A', N'Deux ventilateurs compacts dirigent l’air à travers sept caloducs.
Marque : Noctua
Construction : Simple tour
Ventilation : 2 × NF-A12x25 PWM
Tarif : Prix indicatif de démonstration', 1590, N'/images/products/noctua-nh-u12a.webp'),
    (N'Refroidissement', N'Noctua NH-U12A chromax.black', N'Un refroidisseur à sept caloducs et deux ventilateurs pour les boîtiers acceptant une tour de 158 mm.
Marque : Noctua
Hauteur : 158 mm
Ventilation : 2 × NF-A12x25 PWM', 1810, N'/images/products/noctua-nh-u12a-chromax-black.webp'),
    (N'Refroidissement', N'Noctua NH-U12S', N'Un dissipateur étroit limite l’encombrement au-dessus des barrettes de mémoire.
Marque : Noctua
Construction : Simple tour
Ventilateur : NF-F12 PWM 120 mm', 999, N'/images/products/noctua-nh-u12s.webp'),
    (N'Refroidissement', N'Noctua NH-U12S chromax.black', N'Le radiateur et son ventilateur sont noirs pour s’accorder avec un boîtier sobre.
Marque : Noctua
Construction : Simple tour
Ventilateur : NF-F12 PWM 120 mm', 1199, N'/images/products/noctua-nh-u12s-chromax-black.webp'),
    (N'Refroidissement', N'Noctua NH-U12S redux', N'Un refroidisseur de tour de 120 mm avec un ventilateur gris piloté par la carte mère.
Marque : Noctua
Construction : Simple tour
Ventilateur : NF-P12 redux', 820, N'/images/products/noctua-nh-u12s-redux.webp'),
    (N'Refroidissement', N'Noctua NT-H1 3,5 g', N'Une pâte thermique à appliquer entre le processeur et la base de son refroidisseur.
Marque : Noctua
Quantité : 3,5 g
Conditionnement : Seringue', 199, N'/images/products/noctua-nt-h1-3-5-g.webp'),
    (N'Refroidissement', N'Noctua NT-H2 3,5 g', N'Une pâte thermique de deuxième génération livrée avec des lingettes de nettoyage.
Marque : Noctua
Quantité : 3,5 g
Conditionnement : Seringue', 199, N'/images/products/noctua-nt-h2-3-5-g.webp'),
    (N'Setup Complet', N'Axone Setup Arena UltraWide Ryzen 5', N'Un poste complet pour découvrir le jeu sur PC. La photo regroupe les éléments de ce pack de démonstration.
Marque : Axone
Tour : Axone Arena Start, Ryzen 5 5600G, 16 Go DDR4, SSD 500 Go
Écran : KTC H34S18S 34 pouces
Périphériques : Sandberg Gaming Starter Kit UK
Inclus : Clavier, souris, casque, tapis
Tarif : Prix indicatif de démonstration', 8729, N'/images/products/axone-setup-arena-ultrawide-ryzen-5.webp'),
    (N'Souris Gaming', N'Logitech G G502 HERO', N'Le repose-pouce et les boutons accessibles à l’index conviennent aux jeux riches en raccourcis.
Marque : Logitech G
Connexion : USB filaire
Commandes : 11 boutons programmables', 449, N'/images/products/logitech-g-g502-hero.webp'),
    (N'Souris Gaming', N'Logitech G G903 LIGHTSPEED', N'Les boutons latéraux amovibles permettent d’adapter la souris à chaque main.
Marque : Logitech G
Connexion : LIGHTSPEED
Forme : Ambidextre', 1290, N'/images/products/logitech-g-g903-lightspeed.webp'),
    (N'Souris Gaming', N'Logitech G PRO X SUPERLIGHT 2 Magenta', N'Sa coque légère laisse de la place aux grands mouvements du bras en compétition.
Marque : Logitech G
Connexion : LIGHTSPEED 2,4 GHz
Capteur : HERO 2
Couleur : Magenta', 1499, N'/images/products/logitech-g-pro-x-superlight-2-magenta.webp'),
    (N'Souris Gaming', N'Razer Basilisk V3', N'La molette débrayable et le repose-pouce facilitent le passage du jeu à la navigation.
Marque : Razer
Connexion : USB filaire
Capteur : Focus+ 26K
Commandes : 11 boutons programmables', 499, N'/images/products/razer-basilisk-v3.webp'),
    (N'Souris Gaming', N'Razer DeathAdder V2 Pro', N'Une souris sans fil à coque asymétrique pour les joueurs droitiers.
Marque : Razer
Connexion : HyperSpeed, Bluetooth ou câble
Capteur : Focus+ 20K', 1299, N'/images/products/razer-deathadder-v2-pro.webp'),
    (N'Souris Gaming', N'Sandberg Azazinator Mouse 6400', N'Une souris filaire avec sensibilité réglable directement sur le boîtier.
Marque : Sandberg
Capteur : Optique, jusqu’à 6 400 dpi
Connexion : USB
Tarif : Prix indicatif de démonstration', 149, N'/images/products/sandberg-azazinator-mouse-6400.webp'),
    (N'Stockage SSD', N'Kingston NV2 2 To', N'Un module compact pour installer le système et conserver plusieurs bibliothèques de jeux.
Marque : Kingston
Capacité : 2 To
Format : M.2 2280
Interface : PCIe 4.0 NVMe', 1399, N'/images/products/kingston-nv2-2-to.webp'),
    (N'Stockage SSD', N'Samsung 980 PRO 1 To', N'Un SSD NVMe pour réduire les temps de chargement sur une plateforme PCIe 4.0.
Marque : Samsung
Capacité : 1 To
Format : M.2 2280
Interface : PCIe 4.0 x4', 1399, N'/images/products/samsung-980-pro-1-to.webp'),
    (N'Stockage SSD', N'Samsung 990 PRO 4 To', N'Quatre téraoctets sur un seul emplacement M.2 pour une grande bibliothèque de jeux.
Marque : Samsung
Capacité : 4 To
Format : M.2 2280
Interface : PCIe 4.0 x4', 4499, N'/images/products/samsung-990-pro-4-to.webp'),
    (N'Tapis de souris', N'Sandberg Gamer Mousepad XL', N'Une grande surface textile à base antidérapante pour les déplacements amples de la souris.
Marque : Sandberg
Référence : 520-26
Couleur : Noir
Tarif : Prix indicatif de démonstration', 169, N'/images/products/sandberg-gamer-mousepad-xl.webp'),
    (N'Écrans Gaming', N'KTC H34S18S UltraWide 34 pouces', N'Un écran incurvé ultralarge pour les simulations et les jeux immersifs. La photo présente la dalle montée sur bras.
Marque : KTC
Définition : 3 440 × 1 440
Fréquence : Jusqu’à 180 Hz
Format : 21:9
Tarif : Prix indicatif de démonstration', 3690, N'/images/products/ktc-h34s18s-ultrawide-34-pouces.webp'),
    (N'Équipement streaming', N'Sandberg Streamer USB Microphone RGB', N'Un microphone de bureau pour commenter une partie ou communiquer depuis un poste de streaming.
Marque : Sandberg
Connexion : USB
Éclairage : RGB
Tarif : Prix indicatif de démonstration', 469, N'/images/products/sandberg-streamer-usb-microphone-rgb.webp');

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
