using Microsoft.SemanticKernel;
using HRAnalytics.Application.Abstractions.Data;
using System.ComponentModel;

namespace HRAnalytics.Application.Common.Plugins; // Namespace klasörle aynı olmalı

public class EmployeeSqlPlugin(IDatabaseService databaseService)
{
    [KernelFunction, Description("Veritabanında SQL sorgusu çalıştırır. Tablo ve sütun isimleri tırnak içinde gönderilmelidir.")]
    public async Task<string> ExecuteSql(
        [Description("Çalıştırılacak geçerli SQL sorgusu")] string sql)
    {
        return await databaseService.ExecuteQueryAsync(sql);
    }
}