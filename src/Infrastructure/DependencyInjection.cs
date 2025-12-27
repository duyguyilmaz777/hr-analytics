using HRAnalytics.Application.Abstractions.Data;
using HRAnalytics.Infrastructure.Persistence.Data;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRAnalytics.Infrastructure;
using Microsoft.EntityFrameworkCore;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
{
    // 1. Connection string'i bir kez alıyoruz
    var connectionString = configuration.GetConnectionString("DefaultConnection");

    // 2. Eğer null gelirse uygulama daha başlamadan hata versin ki hatayı bilelim
    if (string.IsNullOrEmpty(connectionString))
    {
        throw new ArgumentNullException("DefaultConnection string bulunamadı! Lütfen appsettings.json dosyasını kontrol edin.");
    }

    // 3. Servis kaydını yapıyoruz
    // sp => lambda ifadesi içinde yukarıdaki değişkeni kullanıyoruz
    services.AddScoped<IDatabaseService>(sp => new DatabaseService(connectionString));
// Örnek: Eğer AppDbContext sınıfın varsa bunu eklemelisin
services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

// Interface ile sınıfı birbirine bağla
services.AddScoped<IAppDbContext>(provider => provider.GetService<AppDbContext>()!);
    return services;
}
}