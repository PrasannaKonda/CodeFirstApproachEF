using CodeFirstEF.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstEF.DAL
{
    public class MyAppDbContext:DbContext
    {
        public MyAppDbContext(DbContextOptions<MyAppDbContext> options):base(options)
        {
            
        }

        public DbSet<Products> Products { get; set; }
    }
}
