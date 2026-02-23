using System.ComponentModel.DataAnnotations;

namespace GolfWarehousePOSTest.Models;

public class PS_DOC_LIN
{
    public int DOC_ID { get; set; }
    [Key]
    public int LIN_SEQ_NO { get; set; }
    public string ITEM_NO { get; set; }
    public decimal PRC { get; set; }
    public decimal QTY_SOLD { get; set; }
    public decimal EXT_PRC { get; set; }
}
