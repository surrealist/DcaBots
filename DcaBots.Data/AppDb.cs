namespace DcaBots.Data;

using Microsoft.EntityFrameworkCore;
using DcaBots.Models;

public class AppDb : DbContext
{
    public AppDb(DbContextOptions<AppDb> options) : base(options)
    {
        //
    } 

    public DbSet<User> Users { get; set; }
    public DbSet<Bot> Bots { get; set; }
    public DbSet<Wallet> Wallets { get; set; }  

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Wallet>().ToTable("wallets");
    }
    
}
