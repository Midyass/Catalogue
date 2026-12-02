using Catalogue.Data.Models;
using Catalogue.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogue.Metier.Services
{
    public class CategoryService
    {
        private readonly CategoryRepository _categoryRepository;

        public CategoryService(CategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public List<Categorie> Lister()
        {
            return _categoryRepository.Lister().ToList();
        }
        
        public void Create(Categorie categorie)
        {
            _categoryRepository.Create(categorie);
        }


    }
}
