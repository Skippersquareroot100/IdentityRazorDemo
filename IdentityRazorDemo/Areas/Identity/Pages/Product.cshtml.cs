using IdentityRazorDemo.Data;
using IdentityRazorDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityRazorDemo.Areas.Identity.Pages
{
    public class ProductModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ProductModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Product NewProduct { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Products.Add(NewProduct);
            _context.SaveChanges();

            TempData["Message"] = "Product added successfully!";
            return RedirectToPage();
        }
    }
}
