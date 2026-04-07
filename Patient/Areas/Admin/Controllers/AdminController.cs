using Patient.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using VMed.Data;

namespace Patient.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class AdminController : Controller
    {
        private VmedDbContext context;

        public AdminController(VmedDbContext ctx)
        {
            context = ctx;
        }

        // GET: AdminController
        //Action
        public IActionResult Index()
        {
            return View();
        }
    }
}
