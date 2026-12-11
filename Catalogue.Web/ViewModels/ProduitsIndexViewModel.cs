using Catalogue.Data.Models;

namespace Catalogue.Web.ViewModels
{
    public class ProduitsIndexViewModel
    {
        public List<Produit> Produits { get; init; } = new();
        public Dictionary<int, (double? Moyenne, int NombreAvis)> Notes { get; init; } = new();
        public string? Recherche { get; init; }
        public int? CategorieId { get; init; }
        public string? Tri { get; init; }
    }
}
