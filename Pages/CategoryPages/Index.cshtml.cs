using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Nyitrai_Kamilla_Lab2.Models;
using Nyitrai_Kamilla_Lab2.Models.ViewModels;

namespace Nyitrai_Kamilla_Lab2.Pages.CategoryPages;

public class IndexModel : PageModel
{
    private readonly Nyitrai_Kamilla_Lab2Context _context;

    public IndexModel(Nyitrai_Kamilla_Lab2Context context)
    {
        _context = context;
    }

    public IList<Category> Category { get; set; } = default!;
    public CategoryIndexData CategoryData { get; set; } = default!;
    public int CategoryID { get; set; }

    public async Task OnGetAsync(int? id)
    {
        CategoryData = new CategoryIndexData();
        CategoryData.Categories = await _context.Category
            .Include(i => i.BookCategories).ThenInclude(b => b.Book).ThenInclude(a => a.Author)
            .OrderBy(i => i.CategoryName)
            .ToListAsync();

        if(id != null)
        {
            CategoryID = id.Value;
            Category category = CategoryData.Categories
                .Where(i => i.ID == id.Value)
                .Single();
            CategoryData.Books = category.BookCategories.Select(s => s.Book);
        }
    }
}
