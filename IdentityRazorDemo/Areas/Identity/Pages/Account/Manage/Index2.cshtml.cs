using IdentityRazorDemo.Data;
using IdentityRazorDemo.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace IdentityRazorDemo.Areas.Identity.Pages.Account.Manage
{
    public class IndexModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ApplicationDbContext _context;

        public IndexModel(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        public string Username { get; set; }

        [BindProperty]
        public InputModel Input { get; set; }

        [BindProperty]
        public Product NewProduct { get; set; }

        public class InputModel
        {
            public string PhoneNumber { get; set; }
        }

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            Username = user.UserName;

            Input = new InputModel
            {
                PhoneNumber = user.PhoneNumber
            };
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (Input.PhoneNumber != user.PhoneNumber)
            {
                user.PhoneNumber = Input.PhoneNumber;
                await _userManager.UpdateAsync(user);
            }

            TempData["Message"] = "Profile updated successfully!";
            return RedirectToPage();
        }

        public IActionResult OnPostAddProduct()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Products.Add(NewProduct);
            _context.SaveChanges();
            TempData["Message"] = "Product added successfully!";
            return RedirectToPage();
        }
    }
}
