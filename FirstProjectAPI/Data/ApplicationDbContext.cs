using FirstProjectAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FirstProjectAPI.Data
    {
    public class ApplicationDbContext : DbContext
        {
        public ApplicationDbContext(DbContextOptions options) : base(options)
            {
            }

        protected ApplicationDbContext()
            {
            }

        //public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        //    {

        //    }



        public DbSet<Employee> Employees { get; set; }
        }
    }
 