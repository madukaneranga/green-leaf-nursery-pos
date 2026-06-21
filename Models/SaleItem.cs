using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace NurseryPOS.Models;

[Table("sale_items")]
public class SaleItem : BaseModel
{
    [PrimaryKey("id", true)]
    public Guid Id { get; set; }

    [Column("sale_id")]
    public Guid SaleId { get; set; }

    [Column("product_id")]
    public Guid? ProductId { get; set; }

    [Column("product_name")]
    public string ProductName { get; set; } = string.Empty;

    [Column("unit_price")]
    public decimal UnitPrice { get; set; }

    [Column("quantity")]
    public int Quantity { get; set; }

    [Column("line_total")]
    public decimal LineTotal { get; set; }
}
