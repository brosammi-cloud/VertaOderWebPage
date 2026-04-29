using VertaOderWebPage.Models;
using Microsoft.EntityFrameworkCore;

namespace VertaOderWebPage.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<OrderModel> Orders => Set<OrderModel>();
}