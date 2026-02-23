using GolfWarehousePOSTest.Data;
using GolfWarehousePOSTest.DTOs;
using GolfWarehousePOSTest.Models;
using Microsoft.EntityFrameworkCore;

namespace GolfWarehousePOSTest.Services;

public class TransactionService : ITransactionService
{
    private readonly GolfWarehouseDbContext _context;

    public TransactionService(GolfWarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<object> CreateTransaction(PosTransactionRequest request)
    {
        using var trx = await _context.Database.BeginTransactionAsync();

        try
        {
            var ticketNo = DateTime.Now.Ticks.ToString("yyMMddHHmmssfff");
            decimal total = 0;

            var header = new PS_DOC_HDR
            {
                STR_ID = request.StoreId,
                STA_ID = request.StationId,
                DRW_ID = request.DrawerId,
                TKT_NO = ticketNo,
                CUST_NO = request.CustomerNo,
                TKT_DT = DateTime.Now.Date,
                DOC_GUID = Guid.NewGuid()
            };

            _context.PS_DOC_HDR.Add(header);
            await _context.SaveChangesAsync();

            int seq = 1;

            foreach (var line in request.Lines)
            {
                var barcode = await _context.IM_BARCOD
                    .FirstAsync(x => x.BARCOD == line.Barcode);

                var item = await _context.IM_ITEM
                    .FirstAsync(x => x.ITEM_NO == barcode.ITEM_NO);

                var price = await _context.IM_PRC
                    .FirstAsync(x => x.ITEM_NO == item.ITEM_NO &&
                                     x.LOC_ID == request.PriceLocationId);

                var inv = await _context.IM_INV
                    .FirstAsync(x => x.ITEM_NO == item.ITEM_NO &&
                                     x.LOC_ID == request.StockLocationId);

                if (inv.QTY_AVAIL < line.Quantity)
                    throw new Exception("Insufficient stock");

                decimal ext = price.PRC * line.Quantity;
                total += ext;

                _context.PS_DOC_LIN.Add(new PS_DOC_LIN
                {
                    DOC_ID = header.DOC_ID,
                    LIN_SEQ_NO = seq++,
                    ITEM_NO = item.ITEM_NO,
                    PRC = price.PRC,
                    QTY_SOLD = line.Quantity,
                    EXT_PRC = ext
                });
            }

            header.LIN_TOT = total;
            await _context.SaveChangesAsync();

            int pseq = 1;

            foreach (var pay in request.Payments)
            {
                _context.PS_DOC_PMT.Add(new PS_DOC_PMT
                {
                    DOC_ID = header.DOC_ID,
                    PMT_SEQ_NO = pseq++,
                    PAY_COD = pay.PaymentCode,
                    AMT = pay.Amount,
                    PAY_DAT = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();
            await trx.CommitAsync();

            return new
            {
                message = "Transaction completed",
                ticketNo,
                total
            };
        }
        catch
        {
            await trx.RollbackAsync();
            throw;
        }

    }
}
