namespace HRAnalytics.Application.Abstractions.Data;

public interface IDatabaseService
{
    Task<string> ExecuteQueryAsync(string sqlQuery);
}