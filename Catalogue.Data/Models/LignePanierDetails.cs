using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogue.Data.Models
{
    public class LignePanierDetails
    {
        public int ProduitId { get; set; }
        public string NomProduit { get; set; } = "";
        public Produit? Produit { get; set; }
        public decimal PrixUnitaire { get; set; }
        public int Quantite { get; set; }
        public decimal SousTotal => PrixUnitaire * Quantite;
    }
}
