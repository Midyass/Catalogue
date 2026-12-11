# Axone — Catalogue MVC

Boutique et interface de gestion en français, réalisées avec ASP.NET Core MVC et SQL Server. Le jeu de démonstration contient 65 produits gaming répartis dans 18 catégories, avec leurs descriptions, prix en MAD et photos locales.

## Préparer la démonstration sous Windows

Prérequis : SDK .NET 10, SQL Server Express LocalDB et utilitaire `sqlcmd`. Depuis la racine du dépôt, dans PowerShell :

1. Installer l’outil de migration s’il est absent.

   ```powershell
   dotnet tool install --global dotnet-ef --version 10.0.15
   ```

2. Créer le schéma avec la migration du projet. La configuration fournie dans `Catalogue.Web/appsettings.json` cible l’instance LocalDB par défaut.

   ```powershell
   dotnet ef database update --project Catalogue.Data --startup-project Catalogue.Web --context CatalogueDbContext
   ```

3. Charger les données dans la même base.

   ```powershell
   $config = Get-Content Catalogue.Web/appsettings.json -Raw | ConvertFrom-Json
   $db = [System.Data.SqlClient.SqlConnectionStringBuilder]::new($config.ConnectionStrings.DefaultConnection)
   sqlcmd -S $db.DataSource -d $db.InitialCatalog -E -b -f 65001 -i scripts/demo-catalogue.sql
   ```

   Si vous avez personnalisé la connexion de développement, utilisez le serveur et la base correspondants pour les deux étapes. Le script peut être relancé. Il conserve les fiches existantes et n’insère que les produits manquants.

4. Lancer `Catalogue.Web` dans Visual Studio ou avec la commande suivante.

   ```powershell
   dotnet run --project Catalogue.Web
   ```

Sur l’adresse locale de l’application, ouvrir `/Home` pour la boutique, `/Panier` pour le panier ou `/?vue=synthese` pour le tableau de bord. La connexion et le paiement sont des aperçus d’interface.

Les [crédits des photos](Catalogue.Web/wwwroot/images/products/credits.html) accompagnent les fichiers livrés.
