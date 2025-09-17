namespace MVCSample.Data;
using Microsoft.EntityFrameworkCore;
using MVCSample.Models;

public class BooksDbContext : DbContext
{
    public BooksDbContext(DbContextOptions<BooksDbContext> options) : base(options)
    {

    }
    
     public DbSet<BooksEntity?> Books { get; set; }
}