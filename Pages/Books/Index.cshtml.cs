using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Banea_Ciprian_Lab2.Data;
using Banea_Ciprian_Lab2.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Banea_Ciprian_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Banea_Ciprian_Lab2Context _context;

        public IndexModel(Banea_Ciprian_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; }
        public BookData BookD { get; set; }
        public int BookID { get; set; }
        public int CategoryID { get; set; }

        // Add this property for the selected author filter
        [BindProperty(SupportsGet = true)]
        public int? SelectedAuthorID { get; set; }

        // Add this property for the list of authors
        public SelectList Authors { get; set; }

        public async Task OnGetAsync(int? id, int? categoryID)
        {
            BookD = new BookData();

            //se va include Author conform cu sarcina de la lab 2
            BookD.Books = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                .ThenInclude(b => b.Category)
                .AsNoTracking()
                .OrderBy(b => b.Title)
                .ToListAsync();

            if (id != null)
            {
                BookID = id.Value;
                Book book = BookD.Books
                    .Where(i => i.ID == id.Value).Single();
                BookD.Categories = book.BookCategories.Select(s => s.Category);
            }
        }

     
    }
}
