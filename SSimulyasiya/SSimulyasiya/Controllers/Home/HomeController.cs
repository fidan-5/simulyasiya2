


using Microsoft.AspNetCore.Mvc;
using SSimulyasiya.DAL;
using SSimulyasiya.Models;
using SSimulyasiya.ViewvModels.Home;

namespace Smulasya2.Controllers.Home
{
    public class HomeController : Controller
    {
        public readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;

        }
        public IActionResult Index()
        {

            List<Member> members = _context.Members.ToList();
            HomeVM homeVM = new HomeVM
            {
                Members = members
            };
            return View(homeVM);
        }
    }
}