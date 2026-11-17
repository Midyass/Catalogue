using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Catalogue.Data.Models
{
    public class Produit
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom ne doit pas depasser 100 caracteres")]
        public String Name { get; set; } = "";

        [Required(ErrorMessage = "La Description est obligatoire")]
        [StringLength(1000, ErrorMessage = "La Description ne doit pas depasser 1000 caracteres")]
        public string Description { get; set; } = "";

        [Required(ErrorMessage = "Le prix est obligatoire")]
        [Range(0, 9999, ErrorMessage = "Le prix doit etre compris entre 0 et 9999")]
        public double Prix { get; set; }

        public string? Image { get; set; }

        public Categorie? Categorie { get; set; }

        public int? IdCategorie { get; set; }

        public List<Avis> Avis { get; set; } = new List<Avis>();

    }
}
