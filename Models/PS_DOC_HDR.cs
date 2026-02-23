using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GolfWarehousePOSTest.Models;

public class PS_DOC_HDR
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int DOC_ID { get; set; }
    public string STR_ID { get; set; }
    public string STA_ID { get; set; }
    public string DRW_ID { get; set; }
    public string TKT_NO { get; set; }
    public string CUST_NO { get; set; }
    public decimal LIN_TOT { get; set; }
    public DateTime TKT_DT { get; set; }
    public Guid DOC_GUID { get; set; }
}
