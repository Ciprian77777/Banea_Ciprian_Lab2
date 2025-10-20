using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Banea_Ciprian_Lab2.Data;
using Banea_Ciprian_Lab2.Models;

namespace Banea_Ciprian_Lab2.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Banea_Ciprian_Lab2.Data.Banea_Ciprian_Lab2Context _context;

        public DetailsModel(Banea_Ciprian_Lab2.Data.Banea_Ciprian_Lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Book? book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .FirstOrDefaultAsync(m => m.ID == id);
            Book = book;
            if (book == null)
            {
                return NotFound();
            }
            else
            {
                Book = book;
            }
            return Page();
        }
    }
}
