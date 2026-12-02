using Catalogue.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogue.Data.Repositories
{
    public class CategoryRepository
    {
        private readonly CatalogueDbContext _context;
        public CategoryRepository(CatalogueDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Categorie> Lister()
        {
            return _context.Categories.ToList();
        }

        public void Create(Categorie categorie)
        {
            _context.Categories.Add(categorie);
            _context.SaveChanges();
        }


    }
}
