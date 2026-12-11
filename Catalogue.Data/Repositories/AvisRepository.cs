using Catalogue.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Catalogue.Data.Repositories
{
    public class AvisRepository
    {
        private readonly CatalogueDbContext _context;

        public AvisRepository(CatalogueDbContext context)
        {
            _context = context;
        }

        public List<Avis> ListerParProduit(int produitId)
        {
            return _context.Avis.AsNoTracking()
                .Where(a => a.ProduitId == produitId)
                .OrderByDescending(a => a.DatePublication)
                .ThenByDescending(a => a.Id)
                .ToList();
        }

        public Avis? TrouverParId(int id)
        {
            return _context.Avis.AsNoTracking().FirstOrDefault(a => a.Id == id);
        }

        public List<Avis> ListerParProduits(int[] produitIds)
        {
            return _context.Avis.AsNoTracking().Where(a => produitIds.Contains(a.ProduitId)).ToList();
        }

        public void Ajouter(Avis avis)
        {
            _context.Avis.Add(avis);
            _context.SaveChanges();
        }

        public void Supprimer(int id)
        {
            var avis = _context.Avis.Find(id);
            if (avis != null)
            {
                _context.Avis.Remove(avis);
                _context.SaveChanges();
            }
        }
    }
}
