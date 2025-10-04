using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using App1.Data;

namespace App1.Pages.Students;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<App1.Models.Student> Students { get; set; } = new List<App1.Models.Student>();

    public async Task OnGetAsync()
    {
        Students = await _context.Students.ToListAsync();
    }
}
