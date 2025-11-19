using FinanceHub.Modules.Core.Data.UnitOfWork;
using FinanceHub.Modules.FinProducts.Loan.Data.Contexts;

namespace FinanceHub.Modules.FinProducts.Loan.Data.UnitOfWork;

public class LoanGoldenUnitOfWork(LoanGoldenDbContext context) : EfUnitOfWork<LoanGoldenDbContext>(context), ILoanGoldenUnitOfWork;
