using GolfWarehousePOSTest.DTOs;

namespace GolfWarehousePOSTest.Services;

public interface ITransactionService
{
    Task<object> CreateTransaction(PosTransactionRequest request);
}
