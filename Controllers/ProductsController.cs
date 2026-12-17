using Microsoft.AspNetCore.Mvc;
using Shop.Models;

namespace Shop.Controllers
{
    public class ProductsController : Controller
    {
        private static readonly List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 25000, Category = "Electronics", Description = "High performance laptop for coding and multitasking." },
            new Product { Id = 2, Name = "Headphones", Price = 1500, Category = "Electronics", Description = "Wireless noise-canceling headphones with clear bass." },
            new Product { Id = 3, Name = "T-Shirt", Price = 350, Category = "Clothing", Description = "100% cotton comfortable casual t-shirt." },
            new Product { Id = 4, Name = "Running Shoes", Price = 1200, Category = "Footwear", Description = "Lightweight sneakers designed for daily running." },
            new Product { Id = 5, Name = "Coffee Mug", Price = 120, Category = "Home", Description = "Ceramic mug for hot tea and coffee." }
        };

        public IActionResult Index(string? search, string? category)
        {
            IEnumerable<Product> query = _products;

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            }

            ViewBag.CurrentSearch = search;
            ViewBag.CurrentCategory = category;
            ViewBag.Categories = _products.Select(p => p.Category).Distinct().ToList();

            return View(query.ToList());
        }

        public IActionResult Details(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}