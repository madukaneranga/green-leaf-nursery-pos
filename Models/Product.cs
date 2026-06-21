using Newtonsoft.Json;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
namespace NurseryPOS.Models;

[Table("products")]
public class Product : BaseModel
{
    [PrimaryKey("id", true)]
    public Guid Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("category")]
    public string Category { get; set; } = "Plants";

    [Column("sku")]
    public string? Sku { get; set; }

    [Column("price")]
    public decimal Price { get; set; }

    [Column("stock_quantity")]
    public int StockQuantity { get; set; }

    [Column("low_stock_threshold")]
    public int LowStockThreshold { get; set; } = 5;

    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    [Column("created_at", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public DateTimeOffset CreatedAt { get; set; }

    [JsonIgnore]
    public bool IsLowStock => StockQuantity <= LowStockThreshold;

    [JsonIgnore]
    public bool HasStock => StockQuantity > 0;
}
