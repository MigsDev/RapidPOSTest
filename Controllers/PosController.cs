using Microsoft.AspNetCore.Http;
using GolfWarehousePOSTest.DTOs;
using GolfWarehousePOSTest.Services;
using Microsoft.AspNetCore.Mvc;

namespace GolfWarehousePOSTest.Controllers;

[Route("api/pos/transactions")]
[ApiController]
public class PosController : ControllerBase
{
    private readonly ITransactionService _service;

    public PosController(ITransactionService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(PosTransactionRequest request)
    {
        var result = await _service.CreateTransaction(request);
        return Ok(result);
    }
}
