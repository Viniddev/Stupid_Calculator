using Microsoft.AspNetCore.Mvc;

namespace WebSocket.Api.Extensions;

public static class ApiResult
{
    public static IActionResult Ok(object data)
        => new JsonResult(new { success = true, data }) { StatusCode = 200 };

    public static IActionResult Ok(object data, string message)
        => new JsonResult(new { success = true, data, message }) { StatusCode = 200 };

    public static IActionResult Accepted(object data)
        => new JsonResult(new { success = true, data }) { StatusCode = 202 };

    public static IActionResult NotFound(string message)
        => new JsonResult(new { success = false, message }) { StatusCode = 404 };

    public static IActionResult BadRequest(string message)
        => new JsonResult(new { success = false, message }) { StatusCode = 400 };

    public static IActionResult BadRequest(string message, object data)
        => new JsonResult(new { success = false, message, data }) { StatusCode = 400 };

    public static IActionResult Erro(int statusCode, string message)
        => new JsonResult(new { success = false, message }) { StatusCode = statusCode };
}