using System.ComponentModel.DataAnnotations;

namespace GolfWarehousePOSTest.Models;

public class IM_PRC
{
    [Key]
    public string ITEM_NO { get; set; }
    public string LOC_ID { get; set; }
    public decimal PRC { get; set; }
}
