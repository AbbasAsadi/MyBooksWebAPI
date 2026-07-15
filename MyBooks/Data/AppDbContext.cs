using Microsoft.EntityFrameworkCore;
using MyBooks.Data.Models;

namespace MyBooks.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Book_Author>()
            .HasOne(b => b.Book)
            .WithMany(book => book.Book_Authors)
            .HasForeignKey(b => b.BookId);

        modelBuilder.Entity<Book_Author>()
            .HasOne(b => b.Author)
            .WithMany(book => book.Book_Authors)
            .HasForeignKey(b => b.AuthorId);
    }

    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Book_Author> Books_Authors { get; set; }
    public DbSet<Publisher> Publishers { get; set; }

}