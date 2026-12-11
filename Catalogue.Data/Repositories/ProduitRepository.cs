using Catalogue.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Catalogue.Data.Repositories
{
    public class ProduitRepository
    {
        private readonly CatalogueDbContext _context;

        public ProduitRepository(CatalogueDbContext context)
        {
            _context = context;
        }

        public List<Produit> Lister(string? recherche, int? categorieId, string? tri)
        {
            var produits = AvecCategorie();

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                string terme = recherche.Trim();
                produits = produits.Where(p => p.Name.Contains(terme) || p.Description.Contains(terme));
            }

            if (categorieId.HasValue)
            {
                produits = produits.Where(p => p.IdCategorie == categorieId.Value);
            }

            return tri switch
            {
                "prix_asc" => produits.OrderBy(p => p.Prix).ThenBy(p => p.Name).ToList(),
                "prix_desc" => produits.OrderByDescending(p => p.Prix).ThenBy(p => p.Name).ToList(),
                "nom_desc" => produits.OrderByDescending(p => p.Name).ToList(),
                _ => produits.OrderBy(p => p.Name).ToList()
            };
        }

        public Produit? TrouverParId(int id)
        {
            return AvecCategorie().FirstOrDefault(p => p.Id == id);
        }

        public List<Produit> ListerParIds(int[] ids)
        {
            return _context.Produits.AsNoTracking().Where(p => ids.Contains(p.Id)).ToList();
        }

        public void Ajouter(Produit produit)
        {
            _context.Produits.Add(produit);
            _context.Entry(produit).Property<int?>("CategorieId").CurrentValue = produit.IdCategorie;
            _context.SaveChanges();
        }

        public void Modifier(Produit produit)
        {
            var existant = _context.Produits.Find(produit.Id);
            if (existant == null)
            {
                return;
            }

            existant.Name = produit.Name;
            existant.Description = produit.Description;
            existant.Prix = produit.Prix;
            existant.Image = produit.Image;
            existant.IdCategorie = produit.IdCategorie;
            _context.Entry(existant).Property<int?>("CategorieId").CurrentValue = produit.IdCategorie;
            _context.SaveChanges();
        }

        public void Supprimer(int id)
        {
            var produit = _context.Produits.Find(id);
            if (produit != null)
            {
                _context.Produits.Remove(produit);
                _context.SaveChanges();
            }
        }

        public bool Existe(int id)
        {
            return _context.Produits.Any(p => p.Id == id);
        }

        private IQueryable<Produit> AvecCategorie()
        {
            // Les anciens formulaires enregistraient parfois uniquement IdCategorie.
            return from produit in _context.Produits.AsNoTracking()
                   let categorieId = EF.Property<int?>(produit, "CategorieId") ?? produit.IdCategorie
                   join categorie in _context.Categories on categorieId equals (int?)categorie.Id into categories
                   from categorie in categories.DefaultIfEmpty()
                   select new Produit
                   {
                       Id = produit.Id,
                       Name = produit.Name,
                       Description = produit.Description,
                       Prix = produit.Prix,
                       Image = produit.Image,
                       IdCategorie = categorieId,
                       Categorie = categorie
                   };
        }
    }
}
