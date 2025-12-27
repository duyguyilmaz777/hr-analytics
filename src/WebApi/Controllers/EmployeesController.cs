using HRAnalytics.Application.Features.Employees.Commands.ImportEmployees;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HRAnalytics.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class EmployeesController(IMediator mediator) : ControllerBase
{
    [HttpPost("import")]
    public async Task<IActionResult> Import()
    {
        var result = await mediator.Send(new ImportEmployeesCommand());
        return Ok(new { 
            message = "Çalışan verileri başarıyla sisteme aktarıldı.", 
            count = result 
        });
    }
}