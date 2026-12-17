
using System.Buffers;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using red_black_tree_Web.Controllers;

namespace red_black_tree_Web.Controllers
{
    public class TreeController(RedBlackTree tree) : Controller
    {
        private readonly RedBlackTree _tree = tree;

        public IActionResult Index(int? searchValue)
        {
            ViewBag.Message = TempData["Message"];
            ViewBag.TreeJson = JsonSerializer.Serialize(_tree.Root);

            if (searchValue.HasValue)
            {
                var foundNode = _tree.Search(searchValue.Value);
                if (foundNode != null)
                {
                    ViewBag.FoundValue = foundNode.Value;
                    ViewBag.Message = $"Узел {foundNode.Value} найден!";
                }
                else
                {
                    ViewBag.Message = $"Число {searchValue.Value} не найдено в дереве.";
                }

            }
            ViewBag.InOrder = string.Join(", ", _tree.GetInOrder());

            return View();
        }

        [HttpPost]
        public IActionResult Insert(int value)
        {
            _tree.Insert(value);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Clear()
        {
            _tree.Clear();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult GenerateRandom()
        {
            _tree.GenerateRandom(10);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int value)
        {
            bool deleted = _tree.Delete(value);
            TempData["Message"] = deleted
                ? $"Узел {value} удалён."
                : $"Число {value} не найдено в дереве.";
            return RedirectToAction("Index");
        }
    }
}
