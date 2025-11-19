using FinanceHub.Modules.FinProducts.Loan.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceHub.Modules.FinProducts.Loan.Data.Contexts;

public class LoanGoldenDbContext(DbContextOptions<LoanGoldenDbContext> options) : DbContext(options)
{
    public DbSet<LoanGoldenRecord> LoanGoldenRecords => Set<LoanGoldenRecord>();
    public DbSet<LoanExportRecord> LoanExportRecords => Set<LoanExportRecord>();
}
