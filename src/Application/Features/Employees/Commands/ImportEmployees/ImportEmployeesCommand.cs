using MediatR;

namespace HRAnalytics.Application.Features.Employees.Commands.ImportEmployees;

public sealed record ImportEmployeesCommand : IRequest<int>;

