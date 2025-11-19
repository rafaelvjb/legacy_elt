using FinanceHub.Modules.Core.Data.UnitOfWork;
using FinanceHub.Modules.FinProducts.Loan.Data.Contexts;

namespace FinanceHub.Modules.FinProducts.Loan.Data.UnitOfWork;

public class LoanStagingUnitOfWork(LoanStagingDbContext context) : EfUnitOfWork<LoanStagingDbContext>(context), ILoanStagingUnitOfWork;
