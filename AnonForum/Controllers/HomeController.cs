using System.Diagnostics;
using AnonForum.Data.Context;
using AnonForum.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnonForum.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly BoardContext _boardContext;

        public HomeController(ILogger<HomeController> logger, BoardContext boardContext)
        {
            _logger = logger;
            _boardContext = boardContext;
        }

        public async Task<IActionResult> Index()
        {
            var boards = await _boardContext.Boards.ToListAsync();

            HomeModel homeModel = new HomeModel { boards=boards };

            return View(homeModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult AboutUs()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
