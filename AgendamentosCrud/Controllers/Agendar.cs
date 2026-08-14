using Microsoft.AspNetCore.Mvc;

namespace AgendamentosCrud.Controllers
{
    public class Agendar : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
