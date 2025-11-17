using Ispit.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace Ispit.API
{
    public class AppDbContext : DbContext
    {
        public DbSet<ShoppingItem> ShoppingItems { get; set; }


        public AppDbContext() { }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=ShoppingDB;Trusted_Connection=True");

            base.OnConfiguring(optionsBuilder);
        }
    }

}
