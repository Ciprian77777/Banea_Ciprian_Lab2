using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Banea_Ciprian_Lab2.Data
{
    // Aceasta clasă moștenește IdentityDbContext, care la rândul său moștenește DbContext
    public class LibraryIdentityContext : IdentityDbContext<IdentityUser>
    {
        // Constructorul primește opțiunile DbContext
        public LibraryIdentityContext(DbContextOptions<LibraryIdentityContext> options)
            : base(options)
        {
        }

        // Aici poți adăuga DbSet-uri pentru entitățile tale
        // ex: public DbSet<Book> Books { get; set; }
    }
}
