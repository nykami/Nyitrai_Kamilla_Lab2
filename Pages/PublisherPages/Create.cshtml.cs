using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Nyitrai_Kamilla_Lab2.Models;

namespace Nyitrai_Kamilla_Lab2.Pages.PublisherPages
{
    public class CreateModel : PageModel
    {
        private readonly Nyitrai_Kamilla_Lab2Context _context;

        public CreateModel(Nyitrai_Kamilla_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Publisher Publisher { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Set<Publisher>().Add(Publisher);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}