using FinanceHub.Modules.FinProducts.Contracts.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace FinanceHub.Modules.FinProducts.Loan.Adapters;

public class LoanDataSourceAdapterFactory(IServiceProvider provider)
{
    public ILoanDataSourceAdapter Resolve(DataSourceType type) => type switch
    {
        DataSourceType.Csv or DataSourceType.Json or DataSourceType.Xml => provider.GetRequiredService<CsvLoanDataSourceAdapter>(),
        DataSourceType.Sql or DataSourceType.Oracle or DataSourceType.Teradata => provider.GetRequiredService<SqlLoanDataSourceAdapter>(),
        _ => provider.GetRequiredService<CsvLoanDataSourceAdapter>()
    };
}
