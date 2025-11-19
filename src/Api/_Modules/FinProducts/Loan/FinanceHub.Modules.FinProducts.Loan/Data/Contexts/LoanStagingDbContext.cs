using FinanceHub.Modules.FinProducts.Loan.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceHub.Modules.FinProducts.Loan.Data.Contexts;

public class LoanStagingDbContext(DbContextOptions<LoanStagingDbContext> options) : DbContext(options)
{
    public DbSet<LoanStagingRecord> LoanStagingRecords => Set<LoanStagingRecord>();
}
