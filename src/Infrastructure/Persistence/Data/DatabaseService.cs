using System.Data;
using Dapper; 
using Npgsql;
using Newtonsoft.Json;
using HRAnalytics.Application.Abstractions.Data;

namespace HRAnalytics.Infrastructure.Persistence.Data;

// Primary Constructor kullanıyorsan: (string connectionString)
public class DatabaseService(string connectionString) : IDatabaseService
{
    public async Task<string> ExecuteQueryAsync(string sqlQuery)
    {
        // Burada 'connectionString' parametresini kullandığımız için sarı uyarı gidecek
        using IDbConnection dbConnection = new NpgsqlConnection(connectionString);
        
        dbConnection.Open();

        var results = await dbConnection.QueryAsync(sqlQuery);
        
        return JsonConvert.SerializeObject(results);
    }
}