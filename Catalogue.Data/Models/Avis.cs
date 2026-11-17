using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Catalogue.Data.Models
{
    public class Avis
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de l'auteur est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom de l'auteur ne doit pas depasser 100 caracteres")]
        public string NomAuteur { get; set; } = "";

        [Required(ErrorMessage = "La note est obligatoire")]
        public string Note { get; set; } = "";

        [Required(ErrorMessage = "Le commentaire est obligatoire")]
        [StringLength(1000, ErrorMessage = "Le commentaire ne doit pas depasser 1000 caracteres")]
        public string Commentaire { get; set; } = "";

        public int ProduitId { get; set; }

        public Produit? Produit { get; set; }

        public DateTime DatePublication { get; set; } = DateTime.Now;
    }
}
