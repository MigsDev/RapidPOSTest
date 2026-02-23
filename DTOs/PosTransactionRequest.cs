namespace GolfWarehousePOSTest.DTOs;

public class PosTransactionRequest
{
    public string StoreId { get; set; }
    public string StationId { get; set; }
    public string DrawerId { get; set; }
    public string CustomerNo { get; set; }
    public string StockLocationId { get; set; }
    public string PriceLocationId { get; set; }

    public List<PosLineDto> Lines { get; set; }
    public List<PosPaymentDto> Payments { get; set; }
}

public class PosLineDto
{
    public string Barcode { get; set; }
    public decimal Quantity { get; set; }
}

public class PosPaymentDto
{
    public string PaymentCode { get; set; }
    public decimal Amount { get; set; }
}