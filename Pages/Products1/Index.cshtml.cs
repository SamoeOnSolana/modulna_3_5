using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using App1.Data;

namespace App1.Pages.Products;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<App1.Models.Product> Products { get; set; } = new List<App1.Models.Product>();

    public async Task OnGetAsync()
    {
        Products = await _context.Products.ToListAsync();
    }
}
