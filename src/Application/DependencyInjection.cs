using HRAnalytics.Application.Common.Plugins;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.Reflection;

namespace HRAnalytics.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        // 1. Plugin'i Scoped olarak ekle
        services.AddScoped<EmployeeSqlPlugin>();

        // 2. Kernel'ı Scoped olarak ekle (Hatanın çözümü burası)
        services.AddScoped<Kernel>(sp =>
        {
            // KernelBuilder'ı oluştur
            var builder = Kernel.CreateBuilder();

            // AI Yapılandırmasını uygula
            var provider = configuration["AIConfig:ActiveProvider"];

            #pragma warning disable SKEXP0010
            if (provider == "Google")
            {
                builder.AddOpenAIChatCompletion(
                    modelId: configuration["AIConfig:Google:ModelId"] ?? "gemini-2.0-flash",
                    apiKey: configuration["AIConfig:Google:ApiKey"]!,
                    endpoint: new Uri("https://generativelanguage.googleapis.com/v1beta/openai/")
                );
            }
            else if (provider == "Ollama")
            {
                builder.AddOpenAIChatCompletion(
                    modelId: configuration["AIConfig:Ollama:ModelId"] ?? "phi3:mini",
                    apiKey: "ollama",
                    endpoint: new Uri(configuration["AIConfig:Ollama:Endpoint"] ?? "http://localhost:11434/v1")
                );
            }
            #pragma warning restore SKEXP0010

            // 3. Plugin'i mevcut ServiceProvider (sp) üzerinden çözerek ekle
            // Bu sayede Plugin içindeki Scoped DatabaseService düzgün çalışır
            var kernel = builder.Build();
            var employeePlugin = sp.GetRequiredService<EmployeeSqlPlugin>();
            kernel.Plugins.AddFromObject(employeePlugin, "EmployeeSqlPlugin");

            return kernel;
        });

        return services;
    }
}