using Microsoft.EntityFrameworkCore;
using Mission07_Madruga.Models;

namespace Mission07_Madruga.Data
{
    public class MovieCollectionContext : DbContext
    {
        public MovieCollectionContext(DbContextOptions<MovieCollectionContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Category> Categories => Set<Category>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Map to the exact SQLite table names
            modelBuilder.Entity<Movie>().ToTable("Movies");
            modelBuilder.Entity<Category>().ToTable("Categories");

            // SQLite stores booleans as INTEGER 0/1
            modelBuilder.Entity<Movie>()
                .Property(m => m.Edited)
                .HasConversion<int>();

            modelBuilder.Entity<Movie>()
                .Property(m => m.CopiedToPlex)
                .HasConversion<int>();
        }
    }
}
