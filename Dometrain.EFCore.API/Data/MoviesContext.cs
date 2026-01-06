using Dometrain.EFCore.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Dometrain.EFCore.API.Data
{
    public class MoviesContext : DbContext
    {

        public DbSet<Movie> Movies => Set<Movie>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("connection_string_here");
            base.OnConfiguring(optionsBuilder);
        }

    }
}
