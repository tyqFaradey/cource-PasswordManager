using Microsoft.EntityFrameworkCore;

using Models;

namespace Database;

public class MyDbContext : DbContext
{
    public MyDbContext() { }
    public MyDbContext(DbContextOptions<MyDbContext> options) : base (options) { }
    
    public DbSet<Entry> Entries { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Payment> Payments { get; set; }
    
    public DbSet<AppUser> AppUser { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Entry>()
            .HasOne(e => e.Category)
            .WithMany(c => c.Entries)
            .HasForeignKey(e => e.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}