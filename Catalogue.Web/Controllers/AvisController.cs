using Catalogue.Metier.Services;
using Microsoft.AspNetCore.Mvc;

namespace Catalogue.Web.Controllers
{
    public class AvisController : Controller
    {
        private readonly AvisService _avisService;
        public AvisController(AvisService avisService)
        {
            _avisService = avisService;
        }   

        public IActionResult Index()
        {
            return View();
        }
    }
}
