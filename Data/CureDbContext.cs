using CurePaymentCalculator.Models;
using Microsoft.EntityFrameworkCore;

namespace CurePaymentCalculator.Data
{
    public class CureDbContext : DbContext
    {
        public CureDbContext(DbContextOptions<CureDbContext> options)
            : base(options) { }

        public DbSet<CureCase> CureCases => Set<CureCase>();
    }
}