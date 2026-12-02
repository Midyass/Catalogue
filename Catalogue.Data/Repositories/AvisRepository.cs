using Catalogue.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogue.Data.Repositories
{
    public class AvisRepository
    {
        private readonly CatalogueDbContext _context;

        public AvisRepository(CatalogueDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Avis> Lister()
        {
            return _context.Avis.ToList();
        }

        public void Create(Avis avis)
        {
            _context.Avis.Add(avis);
            _context.SaveChanges();
        }
    }
}
