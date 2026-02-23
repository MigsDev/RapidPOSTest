using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GolfWarehousePOSTest.Models;

public class IM_INV
{
    
    public string ITEM_NO { get; set; }
    [Key]
    public string LOC_ID { get; set; }
    public decimal QTY_AVAIL { get; set; }
}
