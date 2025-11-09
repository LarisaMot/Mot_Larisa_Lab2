using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mot_Larisa_Lab2.Data;
using Mot_Larisa_Lab2.Models;

namespace Mot_Larisa_Lab2.Pages.Borrowings
{
    public class DetailsModel : PageModel
    {
        private readonly Mot_Larisa_Lab2Context _context;

        public DetailsModel(Mot_Larisa_Lab2Context context)
        {
            _context = context;
        }

        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Borrowing = await _context.Borrowing
                .Include(b => b.Member)
                .Include(b => b.Book).ThenInclude(b => b.Author)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Borrowing == null)
                return NotFound();

            return Page();
        }
    }
}
