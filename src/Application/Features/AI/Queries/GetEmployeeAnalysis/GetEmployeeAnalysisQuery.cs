using MediatR;

namespace HRAnalytics.Application.Features.AI.Queries.GetEmployeeAnalysis;

// Kullanıcıdan gelen soruyu paketler ve Handler'a taşır.
public sealed record GetEmployeeAnalysisQuery(string Question) : IRequest<string>;