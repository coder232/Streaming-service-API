using KochetovStreaming.Services;
using Microsoft.AspNetCore.Mvc;

namespace KochetovStreaming.Controllers;

public static class ResultExtensions
{
    public static IActionResult ToErrorResult(this ControllerBase c, ServiceResult r) => r.Status switch
    {
        ResultStatus.NotFound => c.NotFound(r.Message),
        ResultStatus.BadRequest => c.BadRequest(r.Message),
        ResultStatus.Conflict => c.Conflict(r.Message),
        _ => c.StatusCode(500, r.Message)
    };
}
