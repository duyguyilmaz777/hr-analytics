using MediatR;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace HRAnalytics.Application.Features.AI.Queries.GetEmployeeAnalysis;

public sealed class GetEmployeeAnalysisQueryHandler
    : IRequestHandler<GetEmployeeAnalysisQuery, string>
{
    private readonly Kernel _kernel;

    public GetEmployeeAnalysisQueryHandler(Kernel kernel)
    {
        _kernel = kernel;
    }

    public async Task<string> Handle(
        GetEmployeeAnalysisQuery request,
        CancellationToken cancellationToken)
    {
        var structuredPrompt = $"""
    Sen bir PostgreSQL uzmanısın. 
    
    GÖREVİN:
    1. Kullanıcının sorusunu analiz et.
    2. Uygun SQL sorgusunu oluştur.
    3. OLUŞTURDUĞUN SORGULARI MUTLAKA 'EmployeeSqlPlugin' içindeki 'ExecuteSql' fonksiyonunu kullanarak ÇALIŞTIR.
    4. Fonksiyondan dönen cevabı kullanıcıya açıkla.

    KURALLAR:
    - Tablo ve sütunları her zaman çift tırnak (" ") içinde kullan.
    - SORGULARI SADECE YAZMA, MUTLAKA ÇALIŞTIR.

    Kullanıcı Sorusu: {request.Question}
    """;

        // 2. Ayarlar: Temperature = 0 yaparak AI'nın daha tutarlı olmasını sağlıyoruz.
        var executionSettings = new OpenAIPromptExecutionSettings
        {
            ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions,
            Temperature = 0 // Daha deterministik (kesin) sonuçlar için
        };

        // 3. Fonksiyon Oluşturma
        var function = _kernel.CreateFunctionFromPrompt(
            structuredPrompt, // Ham soru yerine yapılandırılmış prompt'u veriyoruz
            executionSettings: executionSettings
        );

        // 4. Çalıştırma
        var result = await _kernel.InvokeAsync(
            function,
            cancellationToken: cancellationToken
        );

        return result.GetValue<string>() ?? string.Empty;
    }
}