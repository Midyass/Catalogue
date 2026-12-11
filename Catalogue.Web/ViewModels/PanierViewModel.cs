using Catalogue.Data.Models;

namespace Catalogue.Web.ViewModels
{
    public class PanierViewModel
    {
        public PanierViewModel(IReadOnlyList<LignePanierDetails> lignes)
        {
            Lignes = lignes;
        }

        public IReadOnlyList<LignePanierDetails> Lignes { get; }
        public int QuantiteTotale => Lignes.Sum(ligne => ligne.Quantite);
        public decimal Total => Lignes.Sum(ligne => ligne.SousTotal);
    }
}
