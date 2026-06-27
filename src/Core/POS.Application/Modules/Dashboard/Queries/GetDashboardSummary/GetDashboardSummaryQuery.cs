using MediatR;
using POS.Application.Modules.Dashboard.Dtos;

namespace POS.Application.Modules.Dashboard.Queries.GetDashboardSummary;

public record GetDashboardSummaryQuery() : IRequest<DashboardSummaryDto>;
