using HRAnalytics.Application;
using HRAnalytics.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// 1. Katman Kayıtları
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication(builder.Configuration);

// 2. Web API Servisleri
builder.Services.AddControllers();

// 3. Swagger Servisleri (Eksik olan kısım burasıydı)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4. HTTP Pipeline Yapılandırması
if (app.Environment.IsDevelopment())
{
    // Geliştirme ortamında Swagger'ı aktif et
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "HR Analytics API V1");
        c.RoutePrefix = "swagger"; // localhost:5000/swagger adresinde çalışmasını sağlar
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

Console.WriteLine(">>> HR Analytics API Ayağa Kalktı! <<<");
Console.WriteLine(">>> Swagger adresi: http://localhost:5000/swagger <<<");

app.Run();