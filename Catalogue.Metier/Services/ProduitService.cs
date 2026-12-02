using Catalogue.Data.Models;
using Catalogue.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Text;

namespace Catalogue.Metier.Services
{
    public class ProduitService
    {
        private readonly ProduitRepository _produitRepository;

        public ProduitService(ProduitRepository produitRepository)
        {
            _produitRepository = produitRepository;
        }

        public List<Produit> Lister()
        {
            return _produitRepository.Lister().ToList();
        }

        public void Create(Produit produit)
        {
            _produitRepository.Create(produit);
        }

        public List<Produit> ListByTopRating()
        {
            return _produitRepository.Lister().OrderByDescending(static p => p.Avis.Count > 0 ? p.Avis.Average(a => double.TryParse(a.Note, out double result) ? result : 0)
                   : 0)
               .ToList();
        }

        public List<Produit> ListByName()
        {
            return _produitRepository.Lister().OrderBy(p => p.Name).ToList();
        }
    }
}
