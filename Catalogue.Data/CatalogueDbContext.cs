using Catalogue.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogue.Data
{
    public class CatalogueDbContext : DbContext
    {
        public CatalogueDbContext(DbContextOptions<CatalogueDbContext> options)
            : base(options)
        {

        }
        public DbSet<Produit> Produits { get; set; }

        public DbSet<Categorie> Categories { get; set; }

        public DbSet<Avis> Avis { get; set; }
    }
}
