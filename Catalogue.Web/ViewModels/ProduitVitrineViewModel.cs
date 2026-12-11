using Catalogue.Data.Models;

namespace Catalogue.Web.ViewModels
{
    public record ProduitVitrineViewModel(Produit Produit, double? Moyenne, int NombreAvis);
}
