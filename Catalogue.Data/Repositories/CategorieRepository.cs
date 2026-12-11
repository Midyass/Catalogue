using Catalogue.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Catalogue.Data.Repositories
{
    public class CategorieRepository
    {
        private readonly CatalogueDbContext _context;

        public CategorieRepository(CatalogueDbContext context)
        {
            _context = context;
        }

        public List<Categorie> Lister()
        {
            return _context.Categories.AsNoTracking().OrderBy(c => c.Name).ToList();
        }

        public Categorie? TrouverParId(int id)
        {
            return _context.Categories.AsNoTracking().FirstOrDefault(c => c.Id == id);
        }

        public bool NomExiste(string nom, int? idExclu)
        {
            string nomNormalise = nom.Trim().ToUpperInvariant();
            return _context.Categories.Any(c => (!idExclu.HasValue || c.Id != idExclu.Value)
                && c.Name.Trim().ToUpper() == nomNormalise);
        }

        public bool ContientProduits(int id)
        {
            return _context.Produits.Any(p => (EF.Property<int?>(p, "CategorieId") ?? p.IdCategorie) == id);
        }

        public void Ajouter(Categorie categorie)
        {
            _context.Categories.Add(categorie);
            _context.SaveChanges();
        }

        public void Modifier(Categorie categorie)
        {
            var existante = _context.Categories.Find(categorie.Id);
            if (existante != null)
            {
                existante.Name = categorie.Name;
                _context.SaveChanges();
            }
        }

        public void Supprimer(int id)
        {
            var categorie = _context.Categories.Find(id);
            if (categorie != null)
            {
                _context.Categories.Remove(categorie);
                _context.SaveChanges();
            }
        }
    }
}
