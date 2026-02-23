using System.ComponentModel.DataAnnotations;

namespace GolfWarehousePOSTest.Models;

public class IM_ITEM
{
    [Key]   
    public string ITEM_NO { get; set; }
    public string DESCR { get; set; }
    public bool IS_TXBL { get; set; }
}
