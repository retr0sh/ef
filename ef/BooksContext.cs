using Microsoft.EntityFrameworkCore;

namespace ConsoleApp6;

public class BooksContext : DbContext
{
    private const string ConnectionString = "Data Source=books.db";

    public DbSet<Book> Books { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlite(ConnectionString);
}