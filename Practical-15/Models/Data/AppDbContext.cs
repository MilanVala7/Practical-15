using Practical_15.Models.Entities;
using System.Data.Entity;

namespace Practical_15.Models.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=connString") { }

        public DbSet<User> Users { get; set; }
    }
}