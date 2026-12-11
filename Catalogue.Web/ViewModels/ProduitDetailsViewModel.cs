using Catalogue.Data.Models;

namespace Catalogue.Web.ViewModels
{
    public class ProduitDetailsViewModel
    {
        public required Produit Produit { get; init; }
        public List<Avis> Avis { get; init; } = new();
        public double? Moyenne { get; init; }
        public int NombreAvis { get; init; }
        public Avis NouvelAvis { get; init; } = new();
    }
}
