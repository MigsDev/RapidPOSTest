using GolfWarehousePOSTest.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace GolfWarehousePOSTest.Data;

public class GolfWarehouseDbContext : DbContext
{
    public GolfWarehouseDbContext(DbContextOptions<GolfWarehouseDbContext> options)
        : base(options) { }

    public DbSet<PS_DOC_HDR> PS_DOC_HDR { get; set; }
    public DbSet<PS_DOC_LIN> PS_DOC_LIN { get; set; }
    public DbSet<PS_DOC_PMT> PS_DOC_PMT { get; set; }
    public DbSet<IM_ITEM> IM_ITEM { get; set; }
    public DbSet<IM_BARCOD> IM_BARCOD { get; set; }
    public DbSet<IM_INV> IM_INV { get; set; }
    public DbSet<IM_PRC> IM_PRC { get; set; }
}
