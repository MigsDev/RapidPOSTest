using System.ComponentModel.DataAnnotations;

namespace GolfWarehousePOSTest.Models;

public class IM_BARCOD
{
    [Key]
    public string ITEM_NO { get; set; }
    public string BARCOD { get; set; }
}
