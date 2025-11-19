using MediatR;
using FinanceHub.Modules.Core.Features.DateCalculations.Models;

namespace FinanceHub.Modules.Core.Features.DateCalculations;

public record CalculateJobExecutionDateCommand(string JobName, DateTimeOffset RequestedAt) : IRequest<JobExecutionDateResult>;
