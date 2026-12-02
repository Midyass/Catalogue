using Catalogue.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogue.Data.Repositories
{
    public class ProduitRepository
    {
        private readonly CatalogueDbContext _context;

        public ProduitRepository(CatalogueDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Produit> Lister()
        {
            return _context.Produits.ToList();
        }

        public void Create(Produit produit)
        {
            _context.Produits.Add(produit);
            _context.SaveChanges();
        }

    }
}
