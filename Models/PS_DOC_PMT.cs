using System.ComponentModel.DataAnnotations;

namespace GolfWarehousePOSTest.Models;

public class PS_DOC_PMT
{
    public int DOC_ID { get; set; }
    [Key]
    public int PMT_SEQ_NO { get; set; }
    public string PAY_COD { get; set; }
    public decimal AMT { get; set; }
    public DateTime PAY_DAT { get; set; }
}
