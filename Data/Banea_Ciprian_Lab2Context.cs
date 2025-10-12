using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Banea_Ciprian_Lab2.Models;

namespace Banea_Ciprian_Lab2.Data
{
    public class Banea_Ciprian_Lab2Context : DbContext
    {
        public Banea_Ciprian_Lab2Context (DbContextOptions<Banea_Ciprian_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Banea_Ciprian_Lab2.Models.Book> Book { get; set; } = default!;
    }
}
