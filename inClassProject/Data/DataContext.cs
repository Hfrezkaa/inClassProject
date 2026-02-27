using inClassProject.Models;
using Microsoft.EntityFrameworkCore;

namespace inClassProject.Data
{
    internal class DataContext : DbContext
    {

        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\ProjectModels;Initial Catalog=final_project_library_V1;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Define the primary key for your join table
            modelBuilder.Entity<BorrowedBooks>()
                .HasKey(bb => new { bb.UserId, bb.BookId });

            // Stop the "Cycle" error by disabling cascade delete
            modelBuilder.Entity<BorrowedBooks>()
                .HasOne(bb => bb.User)
                .WithMany()
                .HasForeignKey(bb => bb.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<BorrowedBooks>()
                .HasOne(bb => bb.Book)
                .WithMany()
                .HasForeignKey(bb => bb.BookId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
