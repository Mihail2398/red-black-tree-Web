
using Microsoft.AspNetCore.Mvc;
using red_black_tree_Web.Controllers;
using System.Text.Json;

namespace red_black_tree_Web.Controllers
{
    public class TreeController(RedBlackTree tree) : Controller
    {
        private readonly RedBlackTree _tree = tree;

        public IActionResult Index()
        {
            ViewBag.TreeJson = JsonSerializer.Serialize(_tree.Root);
            return View();
        }

        [HttpPost]
        public IActionResult Insert(int value)
        {
            _tree.Insert(value);
            return RedirectToAction("Index");
        }
    }
}
