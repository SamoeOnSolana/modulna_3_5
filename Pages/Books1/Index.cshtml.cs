using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using App1.Data;

namespace App1.Pages.Books;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<App1.Models.Book> Books { get; set; } = new List<App1.Models.Book>();

    public async Task OnGetAsync()
    {
        Books = await _context.Books.ToListAsync();
    }
}
