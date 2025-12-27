using HRAnalytics.Application.Features.AI.Queries.GetEmployeeAnalysis; // Handler'ın namespace'i
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HRAnalytics.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ChatController(IMediator mediator) : ControllerBase
{
    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] AskRequest request)
    {
        // Controller sadece MediatR üzerinden Query'yi tetikler
        var response = await mediator.Send(new GetEmployeeAnalysisQuery(request.Question));
        return Ok(new { answer = response });
    }
}

public sealed record AskRequest(string Question);