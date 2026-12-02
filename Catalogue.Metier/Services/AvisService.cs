using Catalogue.Data.Models;
using Catalogue.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogue.Metier.Services
{
    public class AvisService
    {
        private readonly AvisRepository _avisRepository;

        public AvisService(AvisRepository avisRepository)
        {
            _avisRepository = avisRepository;
        }

        public IEnumerable<Avis> Lister()
        {
            return _avisRepository.Lister();
        }

        public void Create(Avis avis)
        {
            _avisRepository.Create(avis);
        }
    }
}
